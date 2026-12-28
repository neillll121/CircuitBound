using CircuitBound.Core;

namespace CircuitBound.Quiz
{
    public class QuizQuestion
    {
        public string Topic;
        public string Question;
        public string[] Choices;    // The FIRST choice is the correct one. The app shuffles them.
        public string Explanation;
    }

    // All quiz questions. Edit the texts here. Every question needs exactly four choices.
    public static class QuizLibrary
    {
        private static readonly QuizQuestion[] PCAssembly =
        {
            Ask("Safety", "What should you do before you touch the parts inside a PC?",
                "Unplug the PC and wear an anti-static strap.", "Turn on the PC to check the fans.", "Wipe the motherboard with a wet cloth.", "Remove the CPU cooler.",
                "Unplugging prevents electric shock, and the strap stops static electricity from damaging the parts."),
            Ask("Motherboard", "Which part does every other component connect to?",
                "Motherboard", "Hard disk drive", "Side panel", "Monitor",
                "The motherboard lets all the parts send data to each other and share power."),
            Ask("CPU", "How do you place the CPU in its socket?",
                "Match the triangle marks and lower it without force.", "Press it down hard until it clicks.", "Slide it in from the side.", "Place it in any direction, then turn it.",
                "The triangle shows the correct direction. Forcing the CPU can bend the pins or contacts."),
            Ask("CPU cooler", "Why is thermal paste placed between the CPU and the cooler?",
                "It fills tiny gaps so heat moves to the cooler better.", "It glues the CPU to the socket.", "It carries power to the fan.", "It protects the CPU from dust.",
                "Tiny air gaps slow down heat. Thermal paste fills them so the cooler works better."),
            Ask("RAM", "A classmate has many programs open and loses unsaved work when the power goes out. Which part was holding that work?",
                "RAM", "SSD", "Power supply", "Graphics card",
                "RAM is short-term memory. It is cleared when the PC loses power."),
            Ask("Motherboard", "What must you check before you screw the motherboard into the case?",
                "The standoffs line up with the holes in the board.", "The side panel is closed.", "The monitor is connected.", "The hard disk is full.",
                "Standoffs keep the board from touching the metal case, which could cause a short circuit."),
            Ask("Storage", "A client wants Windows to start as fast as possible. Where should you install it?",
                "On the SSD", "On the HDD", "On the RAM", "On the graphics card",
                "An SSD has no moving parts and reads data much faster than an HDD."),
            Ask("Cables", "The PC has a graphics card. Where should you plug in the monitor?",
                "Into the graphics card", "Into the motherboard video port", "Into the power supply", "Into a SATA port",
                "The graphics card creates the images, so the monitor should be connected to it."),
            Ask("Troubleshooting", "You built a PC. The fans spin, but the monitor shows nothing. What should you do first?",
                "Turn it off, unplug it, and check the RAM, graphics card, and cables.", "Replace the motherboard right away.", "Open the power supply and look inside.", "Install Windows again.",
                "Loose parts are a common cause of no display. Never open a power supply because it can hold a dangerous charge."),
            Ask("Disassembly", "You need to remove the motherboard from a finished PC. What must be done before you unscrew it?",
                "Disconnect its cables and remove the graphics card.", "Remove the CPU while the PC is on.", "Take out the feet of the case.", "Connect the keyboard and mouse.",
                "Anything attached to the board or blocking it must come off first, or the board and cables can be damaged.")
        };

        public static QuizQuestion[] GetQuestions(LearningModule module)
        {
            switch (module)
            {
                case LearningModule.PCAssembly: return PCAssembly;
                default: return new QuizQuestion[0];
            }
        }

        private static QuizQuestion Ask(string topic, string question, string correct, string wrong1, string wrong2, string wrong3, string explanation)
        {
            return new QuizQuestion
            {
                Topic = topic, Question = question,
                Choices = new[] { correct, wrong1, wrong2, wrong3 }, Explanation = explanation
            };
        }
    }
}
