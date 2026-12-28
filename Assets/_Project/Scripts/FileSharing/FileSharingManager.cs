using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CircuitBound.Core;
using CircuitBound.PCAssembly;
using CircuitBound.Quiz;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitBound.FileSharing
{
    // Runs the File Sharing screen: learn the topics, share a folder between two PCs, then set up a class server.
    public class FileSharingManager : CardLesson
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

        [Header("Buttons")]
        [SerializeField] private Button previousButton;
        [SerializeField] private Button actionButton;
        [SerializeField] private Image learnTab;
        [SerializeField] private Image peerTab;
        [SerializeField] private Image serverTab;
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

        private readonly Dictionary<NetPartId, PCPart> parts = new Dictionary<NetPartId, PCPart>();
        private readonly Dictionary<NetPartId, NetPartInfo> infos = new Dictionary<NetPartId, NetPartInfo>();
        private readonly Dictionary<NetPartId, StageLabel> labels = new Dictionary<NetPartId, StageLabel>();

        private NetActivity activity;       // Empty while the Learn tab is open.
        private readonly HashSet<int> seenTopics = new HashSet<int>();
        private Transform root;
        private int index;
        private bool stepDone;
        private bool finished;
        private int mistakes;
        private float startTime;
        private Coroutine running;

        private NetStep Step => activity.Steps[index];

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
            foreach (KeyValuePair<NetPartId, StageLabel> item in labels)
            {
                if (!item.Value.IsShown) continue;

                Bounds bounds = parts[item.Key].GetBounds(root);
                Vector3 point = infos[item.Key].LabelBelow
                    ? new Vector3(bounds.center.x, bounds.min.y - 0.25f, bounds.min.z)
                    : new Vector3(bounds.center.x, bounds.max.y + 0.25f, bounds.center.z);
                item.Value.Follow(root.TransformPoint(point), stageCamera, stage, root.gameObject.activeInHierarchy);
            }
        }

        // ---------- AR cards ----------

        public override string[] Cards => FileSharingLibrary.Topics.Select(topic => topic.Card).Where(card => card != "")
            .Append(FileSharingLibrary.PeerToPeer.Card).Append(FileSharingLibrary.SharedServer.Card).ToArray();

        public override string ActivityCard => activity == null ? "" : activity.Card;

        public override void OpenCard(string card)
        {
            if (card == FileSharingLibrary.PeerToPeer.Card)
            {
                ShowPeerToPeer();
                return;
            }
            if (card == FileSharingLibrary.SharedServer.Card)
            {
                ShowServer();
                return;
            }

            int topic = System.Array.FindIndex(FileSharingLibrary.Topics, item => item.Card == card);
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

        public void ShowPeerToPeer()
        {
            Open(FileSharingLibrary.PeerToPeer);
        }

        public void ShowServer()
        {
            Open(FileSharingLibrary.SharedServer);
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
                if (index == FileSharingLibrary.Topics.Length - 1)
                {
                    ShowPeerToPeer();
                    return;
                }
                index++;
            }
            else if (finished)
            {
                if (activity == FileSharingLibrary.PeerToPeer) ShowServer();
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
                ProgressStore.SaveTime(LearningModule.FileSharing, activity.Id, Time.time - startTime);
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

        private void Open(NetActivity newActivity)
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
            partLabel.text = "";
            learnTab.color = activity == null ? activeTabColor : idleTabColor;
            peerTab.color = activity == FileSharingLibrary.PeerToPeer ? activeTabColor : idleTabColor;
            serverTab.color = activity == FileSharingLibrary.SharedServer ? activeTabColor : idleTabColor;
            previousButton.interactable = index > 0 || stepDone || finished;
            actionButton.interactable = true;

            foreach (NetPartId id in parts.Keys) SetVisible(id, false);
            ShowChoices(activity != null && !stepDone && !finished ? Step.Choices : new string[0]);

            if (activity == null) RefreshTopic();
            else RefreshStep();
        }

        private void RefreshTopic()
        {
            NetTopic topic = FileSharingLibrary.Topics[index];
            foreach (NetPartId id in topic.Shown) Place(id);

            Bounds bounds = parts[topic.Shown[0]].GetBounds(root);
            foreach (NetPartId id in topic.Shown) bounds.Encapsulate(parts[id].GetBounds(root));
            // Single models spin slowly. Bigger scenes stay still so their labels are easy to read.
            bool single = topic.Shown.Length == 1;
            stage.LookAt(bounds.center, Mathf.Max(3.5f, bounds.extents.magnitude * (single ? 3.2f : 2.8f)), single);

            bool last = index == FileSharingLibrary.Topics.Length - 1;
            stepText.text = "Topic " + (index + 1) + " of " + FileSharingLibrary.Topics.Length;
            headingText.text = topic.Title;
            bodyText.text = topic.Text;
            actionText.text = last ? "Start the activity" : "Next topic";

            // AR cards can be scanned in any order, so count the topics that were opened.
            seenTopics.Add(index);
            if (seenTopics.Count == FileSharingLibrary.Topics.Length) ProgressStore.MarkDone(LearningModule.FileSharing, Activity.Topics);
        }

        private void RefreshStep()
        {
            foreach (NetPartId id in activity.Devices) Place(id);
            for (int i = 0; i <= index; i++)
            {
                if (i == index && !stepDone) break;
                foreach (NetPartId id in activity.Steps[i].Adds) Place(id);
            }
            stage.LookAt(activity.Focus, activity.Distance, false);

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
            NetStep step = Step;
            actionButton.interactable = false;
            previousButton.interactable = false;

            // Gives the student time to see the green answer.
            yield return new WaitForSeconds(step.Choices.Length > 0 ? 0.6f : 0.1f);

            foreach (NetPartId id in step.Adds) SetVisible(id, true);
            for (float time = 0f; step.Adds.Length > 0 && time < dropSeconds; time += Time.deltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / dropSeconds);
                foreach (NetPartId id in step.Adds)
                {
                    parts[id].transform.localPosition = Vector3.Lerp(infos[id].StartOffset, Vector3.zero, progress);
                }
                yield return null;
            }

            if (step.Sends != NetPartId.None) yield return MovePacket(step.Sends, step.Route, false);
            if (step.Returns != NetPartId.None) yield return MovePacket(step.Returns, step.Route, true);

            running = null;
            stepDone = true;
            Refresh();
        }

        private IEnumerator MovePacket(NetPartId packet, NetPartId[] route, bool backward)
        {
            SetVisible(packet, true);
            for (int i = 0; i < route.Length - 1; i++)
            {
                int from = backward ? route.Length - 1 - i : i;
                int to = backward ? from - 1 : from + 1;
                Vector3 start = infos[route[from]].RoutePoint;
                Vector3 end = infos[route[to]].RoutePoint;
                float seconds = Vector3.Distance(start, end) / packetSpeed;

                for (float time = 0f; time < seconds; time += Time.deltaTime)
                {
                    parts[packet].transform.localPosition = Vector3.Lerp(start, end, time / seconds);
                    yield return null;
                }
            }
            SetVisible(packet, false);
        }

        // ---------- 3D parts ----------

        private void Place(NetPartId id)
        {
            parts[id].transform.localPosition = Vector3.zero;
            SetVisible(id, true);
        }

        private void SetVisible(NetPartId id, bool visible)
        {
            parts[id].SetVisible(visible);
            if (labels.TryGetValue(id, out StageLabel label)) label.Show(visible);
        }

        private void ShowPartName(PCPart part)
        {
            if (part != null) partLabel.text = part.Info.Name;
        }

        private void BuildParts()
        {
            root = new GameObject("Network").transform;
            foreach (NetPartInfo info in FileSharingLibrary.Parts)
            {
                PCPart part = new GameObject().AddComponent<PCPart>();
                part.transform.SetParent(root, false);
                part.Build(info, partMaterial);
                parts.Add(info.NetId, part);
                infos.Add(info.NetId, info);
                if (info.HasLabel) labels.Add(info.NetId, CreateLabel(info.Name));
            }
        }

        // Copies the part label, so the name tags use the same font.
        private StageLabel CreateLabel(string text)
        {
            StageLabel label = StageLabel.Create(partLabel, labelFontSize, labelBackColor, new Vector2(0.5f, 0.5f));
            label.SetText(text);
            return label;
        }
    }
}
