using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CircuitBound.Core;
using CircuitBound.Quiz;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitBound.PCAssembly
{
    // Runs the PC Assembly screen: learn the parts, build the PC step by step, then take it apart.
    public class PCAssemblyManager : CardLesson
    {
        private const string BuildCard = "Build";

        private enum Mode { Parts, Assemble, Disassemble }

        [Header("Stage")]
        [SerializeField] private PCStage stage;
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
        [SerializeField] private Image partsTab;
        [SerializeField] private Image assembleTab;
        [SerializeField] private Image disassembleTab;

        [Header("Quiz")]
        [SerializeField] private QuizManager quiz;

        [Header("Look")]
        [SerializeField] private Color activeTabColor = new Color(0.165f, 0.365f, 0.69f);
        [SerializeField] private Color idleTabColor = new Color(0.13f, 0.2f, 0.34f);
        [SerializeField] private float moveSeconds = 1.2f;

        // The side panel is taught inside the assembly steps, so it is not listed here.
        private static readonly PartId[] Lessons =
        {
            PartId.Case, PartId.Motherboard, PartId.Cpu, PartId.Cooler, PartId.Ram, PartId.Ssd,
            PartId.Hdd, PartId.PowerSupply, PartId.GraphicsCard, PartId.Cables, PartId.Peripherals
        };

        private readonly Dictionary<PartId, PCPart> parts = new Dictionary<PartId, PCPart>();
        private readonly HashSet<PartId> seenParts = new HashSet<PartId>();
        private Transform pc;
        private Mode mode;
        private int index;
        private bool stepDone;
        private bool finished;
        private Coroutine moving;
        private float startTime;

        private AssemblyStep[] Steps => PCPartLibrary.Steps;

        // Taking the PC apart uses the same steps in reverse.
        private int StepIndex => mode == Mode.Disassemble ? Steps.Length - 1 - index : index;

        // Each AR card is named after its part. The Build card opens the assembly steps.
        public override string[] Cards => Lessons.Select(id => id.ToString()).Append(BuildCard).ToArray();

        public override string ActivityCard => mode == Mode.Parts ? "" : BuildCard;

        private void Start()
        {
            BuildParts();
            stage.Attach(pc);
            stage.PartTapped += ShowPartName;
            ShowParts();
        }

        private void OnDestroy()
        {
            stage.PartTapped -= ShowPartName;
        }

        private void Update()
        {
            // The part to install or remove glows until the student acts.
            if (mode == Mode.Parts || stepDone || finished || moving != null) return;

            float glow = 0.35f * (0.5f + 0.5f * Mathf.Sin(Time.time * 4f));
            foreach (PartId id in Steps[StepIndex].Parts) parts[id].SetHighlight(glow);
        }

        // ---------- Called by the buttons ----------

        public void ShowParts()
        {
            Open(Mode.Parts);
        }

        public override void OpenCard(string card)
        {
            if (card == BuildCard)
            {
                ShowAssemble();
                return;
            }

            int lesson = System.Array.FindIndex(Lessons, id => id.ToString() == card);
            if (lesson < 0) return;
            Open(Mode.Parts);
            index = lesson;
            Refresh();
        }

        public void ShowAssemble()
        {
            Open(Mode.Assemble);
        }

        public void ShowDisassemble()
        {
            Open(Mode.Disassemble);
        }

        public void ShowQuiz()
        {
            quiz.Open();
        }

        public void OnPrevious()
        {
            if (moving != null) return;

            if (finished) finished = false;
            else if (stepDone) stepDone = false;
            else if (index > 0) index--;
            Refresh();
        }

        public void OnAction()
        {
            if (moving != null) return;

            if (mode == Mode.Parts)
            {
                if (index == Lessons.Length - 1)
                {
                    ShowAssemble();
                    return;
                }
                index++;
            }
            else if (finished)
            {
                if (mode == Mode.Assemble) ShowDisassemble();
                else ShowQuiz();
                return;
            }
            else if (Steps[StepIndex].Parts.Length > 0 && !stepDone)
            {
                moving = StartCoroutine(MoveParts());
                return;
            }
            else if (index == Steps.Length - 1)
            {
                finished = true;
                Activity activity = mode == Mode.Assemble ? Activity.Assembly : Activity.Disassembly;
                ProgressStore.SaveTime(LearningModule.PCAssembly, activity, Time.time - startTime);
            }
            else
            {
                index++;
                stepDone = false;
            }
            Refresh();
        }

        // ---------- Lesson flow ----------

        private void Open(Mode newMode)
        {
            if (moving != null)
            {
                StopCoroutine(moving);
                moving = null;
            }
            mode = newMode;
            index = 0;
            stepDone = false;
            finished = false;
            startTime = Time.time;
            Refresh();
        }

        private void Refresh()
        {
            partLabel.text = "";
            partsTab.color = mode == Mode.Parts ? activeTabColor : idleTabColor;
            assembleTab.color = mode == Mode.Assemble ? activeTabColor : idleTabColor;
            disassembleTab.color = mode == Mode.Disassemble ? activeTabColor : idleTabColor;
            previousButton.interactable = index > 0 || stepDone || finished;
            actionButton.interactable = true;

            foreach (PCPart part in parts.Values) part.SetHighlight(0f);

            if (mode == Mode.Parts) RefreshPart();
            else RefreshStep();
        }

        private void RefreshPart()
        {
            PartId current = Lessons[index];
            foreach (KeyValuePair<PartId, PCPart> item in parts)
            {
                item.Value.transform.localPosition = Vector3.zero;
                item.Value.SetVisible(item.Key == current);
            }

            PCPart part = parts[current];
            Bounds bounds = part.GetBounds(pc);
            stage.LookAt(bounds.center, bounds.extents.magnitude * 3.4f, true);

            stepText.text = "Part " + (index + 1) + " of " + Lessons.Length;
            headingText.text = part.Info.Name;
            bodyText.text = part.Info.Description;
            actionText.text = index == Lessons.Length - 1 ? "Start assembling" : "Next part";

            // AR cards can be scanned in any order, so count the parts that were opened.
            seenParts.Add(current);
            if (seenParts.Count == Lessons.Length) ProgressStore.MarkDone(LearningModule.PCAssembly, Activity.Parts);
        }

        private void RefreshStep()
        {
            bool removing = mode == Mode.Disassemble;
            AssemblyStep step = Steps[StepIndex];
            PlaceParts();
            stage.LookAt(step.Focus, step.Distance, false);

            stepText.text = "Step " + (index + 1) + " of " + Steps.Length;
            headingText.text = removing ? step.RemoveTitle : step.Title;

            if (finished)
            {
                stepText.text = "Finished";
                headingText.text = removing ? "PC taken apart" : "PC complete";
                bodyText.text = removing
                    ? "You removed every part in a safe order. Next, test yourself with the quiz."
                    : "You built the PC in the correct order. Next, practice taking it apart safely.";
                actionText.text = removing ? "Take the quiz" : "Start disassembly";
                return;
            }

            if (stepDone)
            {
                bodyText.text = removing ? "Removed. Place the part on an anti-static surface." : "Done. Check your work: " + step.Check;
            }
            else
            {
                bodyText.text = removing ? step.RemoveInstruction : step.Instruction;
            }

            bool waiting = step.Parts.Length > 0 && !stepDone;
            if (waiting) actionText.text = removing ? "Remove" : "Install";
            else actionText.text = index == Steps.Length - 1 ? "Finish" : "Next step";
        }

        // Shows every part where it belongs at this point of the lesson.
        private void PlaceParts()
        {
            for (int i = 0; i < Steps.Length; i++)
            {
                bool installed = i < StepIndex || (i == StepIndex && stepDone != (mode == Mode.Disassemble));
                foreach (PartId id in Steps[i].Parts)
                {
                    PCPart part = parts[id];
                    // The motherboard stays on the table because the CPU, cooler and RAM go on it first.
                    part.SetVisible(installed || i == StepIndex || id == PartId.Motherboard);
                    part.transform.localPosition = installed ? Vector3.zero : part.Info.StartOffset;
                }
            }
        }

        private IEnumerator MoveParts()
        {
            actionButton.interactable = false;
            previousButton.interactable = false;
            bool removing = mode == Mode.Disassemble;
            PartId[] ids = Steps[StepIndex].Parts;
            foreach (PartId id in ids) parts[id].SetHighlight(0f);

            for (float time = 0f; time < moveSeconds; time += Time.deltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / moveSeconds);
                if (removing) progress = 1f - progress;
                foreach (PartId id in ids)
                {
                    PartInfo info = parts[id].Info;
                    parts[id].transform.localPosition = progress < 0.5f
                        ? Vector3.Lerp(info.StartOffset, info.ApproachOffset, progress * 2f)
                        : Vector3.Lerp(info.ApproachOffset, Vector3.zero, progress * 2f - 1f);
                }
                yield return null;
            }

            moving = null;
            stepDone = true;
            Refresh();
        }

        private void ShowPartName(PCPart part)
        {
            if (part != null) partLabel.text = part.Info.Name;
        }

        private void BuildParts()
        {
            pc = new GameObject("PC").transform;
            foreach (PartInfo info in PCPartLibrary.Parts)
            {
                PCPart part = new GameObject().AddComponent<PCPart>();
                part.transform.SetParent(pc, false);
                part.Build(info, partMaterial);
                parts.Add(info.Id, part);
            }

            foreach (PCPart part in parts.Values)
            {
                if (part.Info.OnMotherboard) part.transform.SetParent(parts[PartId.Motherboard].transform, false);
            }
        }
    }
}
