using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CircuitBound.Core;
using CircuitBound.PCAssembly;
using CircuitBound.Quiz;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitBound.NetworkSim
{
    // Runs the Network Simulation screen: learn the topics, build a small network, then solve network problems.
    public class NetworkSimManager : CardLesson
    {
        [Header("Stage")]
        [SerializeField] private PCStage stage;
        [SerializeField] private Camera stageCamera;
        [SerializeField] private Material partMaterial;

        [Header("Texts")]
        [SerializeField] private TMP_Text partLabel;
        [SerializeField] private TMP_Text stepText;
        [SerializeField] private TMP_Text headingText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text actionText;

        [Header("Command Prompt")]
        [SerializeField] private GameObject consolePanel;
        [SerializeField] private TMP_Text consoleText;

        [Header("Buttons")]
        [SerializeField] private Button previousButton;
        [SerializeField] private Button actionButton;
        [SerializeField] private Image learnTab;
        [SerializeField] private Image buildTab;
        [SerializeField] private Image troubleshootTab;
        [SerializeField] private Image[] choiceImages;
        [SerializeField] private TMP_Text[] choiceTexts;

        [Header("Quiz")]
        [SerializeField] private QuizManager quiz;

        [Header("Look")]
        [SerializeField] private Color activeTabColor = new Color(0.165f, 0.365f, 0.69f);
        [SerializeField] private Color idleTabColor = new Color(0.13f, 0.2f, 0.34f);
        [SerializeField] private Color choiceColor = new Color(0.165f, 0.365f, 0.69f);
        [SerializeField] private Color correctColor = new Color(0.12f, 0.5f, 0.32f);
        [SerializeField] private Color wrongColor = new Color(0.698f, 0.227f, 0.282f);
        [SerializeField] private float dropSeconds = 0.8f;
        [SerializeField] private float packetSpeed = 3f;
        [SerializeField] private float labelFontSize = 28f;
        [SerializeField] private Color labelBackColor = Color.clear;    // AR uses a dark one.

        // Space kept free under the body text, for the buttons.
        private const float BodyBottom = 185f;
        private const float BodyBottomWithChoices = 312f;

        private readonly Dictionary<SimPartId, PCPart> parts = new Dictionary<SimPartId, PCPart>();
        private readonly Dictionary<SimPartId, SimPartInfo> infos = new Dictionary<SimPartId, SimPartInfo>();
        private readonly Dictionary<SimPartId, StageLabel> labels = new Dictionary<SimPartId, StageLabel>();
        private readonly Dictionary<SimPartId, string> tags = new Dictionary<SimPartId, string>();

        private SimActivity activity;       // Empty while the Learn tab is open.
        private readonly HashSet<int> seenTopics = new HashSet<int>();
        private Transform root;
        private int index;
        private bool stepDone;
        private bool finished;
        private int mistakes;
        private float startTime;
        private Coroutine running;          // A step that is playing. The buttons wait for it.
        private Coroutine topicAnimation;   // The packet that keeps moving in the Learn tab.

        private SimStep Step => activity.Steps[index];

        private void Start()
        {
            BuildParts();
            stage.Attach(root);
            stage.PartTapped += ShowPartName;
            ShowLearn();
        }

        private void OnDestroy()
        {
            stage.PartTapped -= ShowPartName;
        }

        private void LateUpdate()
        {
            // The labels follow their 3D parts on the screen.
            foreach (KeyValuePair<SimPartId, StageLabel> item in labels)
            {
                if (!item.Value.IsShown) continue;

                Bounds bounds = parts[item.Key].GetBounds(root);
                Vector3 point = new Vector3(bounds.center.x, bounds.max.y + 0.1f, bounds.center.z);
                if (infos[item.Key].Label == LabelSide.Below) point = new Vector3(bounds.center.x, bounds.min.y - 0.1f, bounds.min.z);
                if (infos[item.Key].Label == LabelSide.Left) point = new Vector3(bounds.min.x - 0.25f, bounds.center.y, bounds.min.z);
                item.Value.Follow(root.TransformPoint(point), stageCamera, stage, root.gameObject.activeInHierarchy);
            }
        }

        // ---------- AR cards ----------

        public override string[] Cards => NetworkSimLibrary.Topics.Select(topic => topic.Card).Where(card => card != "")
            .Append(NetworkSimLibrary.BuildNetwork.Card).Append(NetworkSimLibrary.Troubleshoot.Card).ToArray();

        public override string ActivityCard => activity == null ? "" : activity.Card;

        public override void OpenCard(string card)
        {
            if (card == NetworkSimLibrary.BuildNetwork.Card)
            {
                ShowBuild();
                return;
            }
            if (card == NetworkSimLibrary.Troubleshoot.Card)
            {
                ShowTroubleshoot();
                return;
            }

            int topic = System.Array.FindIndex(NetworkSimLibrary.Topics, item => item.Card == card);
            if (topic < 0) return;
            ShowLearn();
            index = topic;
            Refresh();
        }

        // ---------- Called by the buttons ----------

        public void ShowLearn()
        {
            Open(null);
        }

        public void ShowBuild()
        {
            Open(NetworkSimLibrary.BuildNetwork);
        }

        public void ShowTroubleshoot()
        {
            Open(NetworkSimLibrary.Troubleshoot);
        }

        public void ShowQuiz()
        {
            quiz.Open();
        }

        public void OnPrevious()
        {
            if (running != null) return;

            if (finished) finished = false;
            else if (stepDone) stepDone = false;
            else if (index > 0) index--;
            Refresh();
        }

        public void OnAction()
        {
            if (running != null) return;

            if (activity == null)
            {
                if (index == NetworkSimLibrary.Topics.Length - 1)
                {
                    ShowBuild();
                    return;
                }
                index++;
            }
            else if (finished)
            {
                if (activity == NetworkSimLibrary.BuildNetwork) ShowTroubleshoot();
                else ShowQuiz();
                return;
            }
            else if (!stepDone)
            {
                if (Step.Choices.Length == 0) running = StartCoroutine(RunStep());
                return;
            }
            else if (index == activity.Steps.Length - 1)
            {
                finished = true;
                ProgressStore.SaveTime(LearningModule.NetworkSim, activity.Id, Time.time - startTime);
            }
            else
            {
                index++;
                stepDone = false;
            }
            Refresh();
        }

        public void OnChoice(int choice)
        {
            if (running != null || activity == null || stepDone || finished) return;

            if (choice == Step.Correct)
            {
                choiceImages[choice].color = correctColor;
                running = StartCoroutine(RunStep());
            }
            else
            {
                // A second tap on the same wrong answer is not a new mistake.
                if (choiceImages[choice].color != wrongColor) mistakes++;
                choiceImages[choice].color = wrongColor;
                bodyText.text = Step.Instruction + "\n<b>Not quite.</b> " + Step.WrongNotes[choice];
            }
        }

        // ---------- Lesson flow ----------

        private void Open(SimActivity newActivity)
        {
            if (running != null)
            {
                StopCoroutine(running);
                running = null;
            }
            activity = newActivity;
            index = 0;
            stepDone = false;
            finished = false;
            mistakes = 0;
            startTime = Time.time;
            Refresh();
        }

        private void Refresh()
        {
            if (topicAnimation != null)
            {
                StopCoroutine(topicAnimation);
                topicAnimation = null;
            }
            partLabel.text = "";
            tags.Clear();
            learnTab.color = activity == null ? activeTabColor : idleTabColor;
            buildTab.color = activity == NetworkSimLibrary.BuildNetwork ? activeTabColor : idleTabColor;
            troubleshootTab.color = activity == NetworkSimLibrary.Troubleshoot ? activeTabColor : idleTabColor;
            previousButton.interactable = index > 0 || stepDone || finished;
            actionButton.interactable = true;

            foreach (SimPartId id in parts.Keys) SetVisible(id, false);
            ShowChoices(activity != null && !stepDone && !finished ? Step.Choices : new string[0]);

            if (activity == null) RefreshTopic();
            else RefreshStep();
        }

        private void RefreshTopic()
        {
            SimTopic topic = NetworkSimLibrary.Topics[index];
            SetTags(topic.Tags);
            foreach (SimPartId id in topic.Shown) Place(id);
            ShowConsole(topic.Console);

            bool room = topic.Shown[0] == SimPartId.Pc1 || topic.Shown[0] == SimPartId.Pc2;
            if (room)
            {
                stage.LookAt(NetworkSimLibrary.RoomFocus, NetworkSimLibrary.RoomDistance, false);
            }
            else
            {
                Bounds bounds = parts[topic.Shown[0]].GetBounds(root);
                foreach (SimPartId id in topic.Shown) bounds.Encapsulate(parts[id].GetBounds(root));
                stage.LookAt(bounds.center, Mathf.Max(3.5f, bounds.extents.magnitude * 3.2f), false);
            }
            if (topic.Path.Length > 0) topicAnimation = StartCoroutine(LoopPacket(topic.Path));

            bool last = index == NetworkSimLibrary.Topics.Length - 1;
            stepText.text = "Topic " + (index + 1) + " of " + NetworkSimLibrary.Topics.Length;
            headingText.text = topic.Title;
            bodyText.text = topic.Text;
            actionText.text = last ? "Start the activity" : "Next topic";

            // AR cards can be scanned in any order, so count the topics that were opened.
            seenTopics.Add(index);
            if (seenTopics.Count == NetworkSimLibrary.Topics.Length) ProgressStore.MarkDone(LearningModule.NetworkSim, Activity.Topics);
        }

        private void RefreshStep()
        {
            // Repeats the changes of all the earlier steps, so Previous always shows the correct network.
            SetTags(activity.Tags);
            for (int i = 0; i <= index; i++)
            {
                SetTags(activity.Steps[i].TagsBefore);
                if (i < index || stepDone) SetTags(activity.Steps[i].TagsAfter);
            }

            foreach (SimPartId id in activity.Devices) Place(id);
            for (int i = 0; i <= index; i++)
            {
                if (i == index && !stepDone) break;
                foreach (SimPartId id in activity.Steps[i].Adds) Place(id);
            }
            if (stepDone && !finished && Step.Unplugs != SimPartId.None) SetVisible(Step.Unplugs, false);

            ShowConsole(finished ? "" : stepDone ? Step.ConsoleAfter : Step.ConsoleBefore);
            stage.LookAt(NetworkSimLibrary.RoomFocus, NetworkSimLibrary.RoomDistance, false);

            if (finished)
            {
                stepText.text = "Finished";
                headingText.text = activity.FinishedTitle;
                bodyText.text = activity.FinishedText + "\nWrong answers: " + mistakes;
                actionText.text = activity.FinishedAction;
                return;
            }

            stepText.text = "Step " + (index + 1) + " of " + activity.Steps.Length;
            headingText.text = Step.Title;
            bodyText.text = stepDone ? Step.Done : Step.Instruction;

            if (stepDone)
            {
                actionText.text = index == activity.Steps.Length - 1 ? "Finish" : "Next step";
            }
            else if (Step.Choices.Length > 0)
            {
                actionText.text = "Choose an answer";
                actionButton.interactable = false;
            }
            else
            {
                actionText.text = Step.Action;
            }
        }

        private void ShowConsole(string text)
        {
            consolePanel.SetActive(text.Length > 0);
            // mspace gives every letter the same width, like a real Command Prompt. noparse shows the < in "<1ms".
            consoleText.text = "<mspace=0.6em><noparse>" + text + "</noparse></mspace>";
        }

        private void SetTags(SimTag[] newTags)
        {
            foreach (SimTag tag in newTags) tags[tag.Part] = tag.Text;
        }

        private void ShowChoices(string[] choices)
        {
            for (int i = 0; i < choiceImages.Length; i++)
            {
                bool used = i < choices.Length;
                choiceImages[i].gameObject.SetActive(used);
                if (!used) continue;

                // The buttons share the row equally, between 3% and 97% of the width.
                RectTransform rect = choiceImages[i].rectTransform;
                float width = 0.94f / choices.Length;
                rect.anchorMin = new Vector2(0.03f + width * i, 0f);
                rect.anchorMax = new Vector2(0.03f + width * (i + 1), 0f);
                choiceImages[i].color = choiceColor;
                choiceTexts[i].text = choices[i];
            }

            Vector2 corner = bodyText.rectTransform.offsetMin;
            corner.y = choices.Length > 0 ? BodyBottomWithChoices : BodyBottom;
            bodyText.rectTransform.offsetMin = corner;
        }

        // ---------- Animation ----------

        private IEnumerator RunStep()
        {
            SimStep step = Step;
            actionButton.interactable = false;
            previousButton.interactable = false;

            // Gives the student time to see the green answer.
            yield return new WaitForSeconds(step.Choices.Length > 0 ? 0.6f : 0.1f);

            foreach (SimPartId id in step.Adds) SetVisible(id, true);
            for (float time = 0f; step.Adds.Length > 0 && time < dropSeconds; time += Time.deltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / dropSeconds);
                foreach (SimPartId id in step.Adds)
                {
                    parts[id].transform.localPosition = Vector3.Lerp(infos[id].StartOffset, Vector3.zero, progress);
                }
                yield return null;
            }

            // Running the moves inside this coroutine means that StopCoroutine stops them too.
            if (step.Sends != SimPartId.None)
            {
                IEnumerator move = MovePacket(step.Sends, GetPoints(step.Route, false));
                while (move.MoveNext()) yield return move.Current;
            }
            if (step.Returns != SimPartId.None)
            {
                IEnumerator move = MovePacket(step.Returns, GetPoints(step.Route, true));
                while (move.MoveNext()) yield return move.Current;
            }

            running = null;
            stepDone = true;
            Refresh();
        }

        private IEnumerator MovePacket(SimPartId packet, Vector3[] points)
        {
            parts[packet].transform.localPosition = points[0];
            SetVisible(packet, true);
            for (int i = 0; i < points.Length - 1; i++)
            {
                float seconds = Vector3.Distance(points[i], points[i + 1]) / packetSpeed;
                for (float time = 0f; time < seconds; time += Time.deltaTime)
                {
                    parts[packet].transform.localPosition = Vector3.Lerp(points[i], points[i + 1], time / seconds);
                    yield return null;
                }
            }
            SetVisible(packet, false);
        }

        // Shows how data moves while the student reads a topic.
        private IEnumerator LoopPacket(Vector3[] points)
        {
            while (true)
            {
                yield return new WaitForSeconds(0.8f);
                IEnumerator move = MovePacket(SimPartId.DataPacket, points);
                while (move.MoveNext()) yield return move.Current;
            }
        }

        private Vector3[] GetPoints(SimPartId[] route, bool backward)
        {
            Vector3[] points = new Vector3[route.Length];
            for (int i = 0; i < route.Length; i++) points[i] = infos[route[backward ? route.Length - 1 - i : i]].RoutePoint;
            return points;
        }

        // ---------- 3D parts ----------

        private void Place(SimPartId id)
        {
            parts[id].transform.localPosition = Vector3.zero;
            SetVisible(id, true);
        }

        private void SetVisible(SimPartId id, bool visible)
        {
            parts[id].SetVisible(visible);
            if (!labels.TryGetValue(id, out StageLabel label)) return;

            label.Show(visible);
            string caption = infos[id].Caption;
            bool hasTag = tags.TryGetValue(id, out string tag);
            label.SetText(!hasTag ? caption : caption.Length == 0 ? tag : caption + "\n" + tag);
        }

        private void ShowPartName(PCPart part)
        {
            if (part != null) partLabel.text = part.Info.Name;
        }

        private void BuildParts()
        {
            root = new GameObject("Network").transform;
            foreach (SimPartInfo info in NetworkSimLibrary.CreateParts())
            {
                PCPart part = new GameObject().AddComponent<PCPart>();
                part.transform.SetParent(root, false);
                part.Build(info, partMaterial);
                parts.Add(info.SimId, part);
                infos.Add(info.SimId, info);
                if (info.Label != LabelSide.None) labels.Add(info.SimId, CreateLabel(info));
            }
        }

        // Copies the part label, so the name tags use the same font.
        private StageLabel CreateLabel(SimPartInfo info)
        {
            // The pivot is the side of the text that touches the 3D part.
            Vector2 pivot = new Vector2(0.5f, 0f);
            if (info.Label == LabelSide.Below) pivot = new Vector2(0.5f, 1f);
            if (info.Label == LabelSide.Left) pivot = new Vector2(1f, 0.5f);
            return StageLabel.Create(partLabel, labelFontSize, labelBackColor, pivot);
        }
    }
}
