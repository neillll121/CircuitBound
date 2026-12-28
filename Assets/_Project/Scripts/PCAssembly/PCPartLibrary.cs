using System.Collections.Generic;
using UnityEngine;

namespace CircuitBound.PCAssembly
{
    public enum PartId
    {
        Case, Motherboard, Cpu, Cooler, Ram, PowerSupply, Ssd, Hdd, GraphicsCard, Cables, SidePanel, Peripherals
    }

    // One simple block of a 3D part: a box, a cylinder, or a straight piece of cable.
    public class Shape
    {
        public PrimitiveType Type;
        public Vector3 Position;
        public Vector3 Size;
        public Vector3 Rotation;
        public Color Color;

        // Only for cables: the piece runs from Position to End.
        public bool IsCable;
        public Vector3 End;
    }

    // A PC part: its name, what it does, its shapes, and where it waits before it is installed.
    public class PartInfo
    {
        public PartId Id;
        public string Name;
        public string Description;
        public bool OnMotherboard;      // Moves together with the motherboard.
        public Vector3 StartOffset;     // Where the part waits, measured from its final place.
        public Vector3 ApproachOffset;  // The point it passes through on the way in.
        public List<Shape> Shapes = new List<Shape>();
    }

    // One step of the lesson. A step without parts is a check or a preparation step.
    public class AssemblyStep
    {
        public string Title;
        public string Instruction;
        public string Check;
        public string RemoveTitle;
        public string RemoveInstruction;
        public PartId[] Parts = new PartId[0];
        public Vector3 Focus;
        public float Distance;
    }

    // All lesson content for the PC Assembly module. Edit the texts here.
    // Sizes: 1 unit is about 10 cm. The open side of the case faces the camera (negative Z).
    public static class PCPartLibrary
    {
        private static readonly Color Steel = Rgb(120, 130, 146);
        private static readonly Color DarkSteel = Rgb(74, 82, 98);
        private static readonly Color Black = Rgb(38, 41, 48);
        private static readonly Color Grey = Rgb(92, 97, 107);
        private static readonly Color Silver = Rgb(196, 202, 210);
        private static readonly Color Board = Rgb(28, 98, 78);
        private static readonly Color Gold = Rgb(222, 178, 74);
        private static readonly Color Blue = Rgb(58, 128, 220);
        private static readonly Color Red = Rgb(206, 66, 66);
        private static readonly Color Yellow = Rgb(236, 196, 62);
        private static readonly Color White = Rgb(232, 235, 240);

        public static readonly PartInfo[] Parts =
        {
            BuildCase(), BuildMotherboard(), BuildCpu(), BuildCooler(), BuildRam(), BuildPowerSupply(),
            BuildSsd(), BuildHdd(), BuildGraphicsCard(), BuildCables(), BuildSidePanel(), BuildPeripherals()
        };

        private static readonly Vector3 BoardView = new Vector3(-4.9f, 0.6f, 0f);
        private static readonly Vector3 CaseView = new Vector3(0f, 0f, 0f);
        private static readonly Vector3 LowCaseView = new Vector3(0f, -0.5f, -0.5f);

        public static readonly AssemblyStep[] Steps =
        {
            new AssemblyStep
            {
                Title = "Prepare the work area",
                Instruction = "A classmate needs a working desktop PC. Clear a flat table, wear an anti-static wrist strap, and keep every part unplugged. Check that the parts match: the CPU fits the socket, the RAM type fits the slots, and the power supply has enough watts.",
                RemoveTitle = "Sort and store the parts",
                RemoveInstruction = "The PC is fully taken apart. Put each part in an anti-static bag, label it, and keep the screws together so the PC can be built again.",
                Focus = BoardView, Distance = 5.6f
            },
            new AssemblyStep
            {
                Title = "Install the CPU",
                Instruction = "Lift the socket lever. Match the small triangle on the CPU with the one on the socket, then lower the CPU straight down. Never push it. Close the lever to lock it.",
                Check = "The CPU sits flat and the lever is locked.",
                RemoveTitle = "Remove the CPU",
                RemoveInstruction = "Lift the socket lever, then raise the CPU straight up by its edges. Do not touch the pins or contacts.",
                Parts = new[] { PartId.Cpu }, Focus = new Vector3(-5.1f, 1.1f, 0.3f), Distance = 4.2f
            },
            new AssemblyStep
            {
                Title = "Attach the CPU cooler",
                Instruction = "Put a pea-sized dot of thermal paste on the CPU, unless the cooler already has paste. Set the cooler on top, tighten the screws in a cross pattern, and plug its fan into the CPU_FAN header.",
                Check = "The cooler does not wobble and its fan cable is connected.",
                RemoveTitle = "Remove the CPU cooler",
                RemoveInstruction = "Unplug the fan cable. Loosen the screws in a cross pattern, twist the cooler gently to free the paste, and lift it off. Clean off the old paste.",
                Parts = new[] { PartId.Cooler }, Focus = new Vector3(-5.1f, 1.1f, 0.1f), Distance = 4.6f
            },
            new AssemblyStep
            {
                Title = "Insert the RAM",
                Instruction = "Open the clips on the slots. Match the notch on each stick with the slot, then press down on both ends until the clips click. For two sticks, use the slots your motherboard manual recommends.",
                Check = "Both clips are closed and the sticks are level.",
                RemoveTitle = "Remove the RAM",
                RemoveInstruction = "Push the clips outward. The sticks pop up. Pull them straight out and hold them by the edges.",
                Parts = new[] { PartId.Ram }, Focus = new Vector3(-4.9f, 1.0f, 0.2f), Distance = 4.8f
            },
            new AssemblyStep
            {
                Title = "Get the case ready",
                Instruction = "Remove the side panel and set the case beside the motherboard. Fit the I/O shield at the back if it is separate, and check that the standoffs line up with the holes in the motherboard.",
                Check = "There is one standoff under each motherboard screw hole, and no extra ones.",
                RemoveTitle = "Set the case aside",
                RemoveInstruction = "The case is empty now. Check for loose screws inside, then set it aside.",
                Parts = new[] { PartId.Case }, Focus = new Vector3(-2.0f, 0.6f, 0f), Distance = 13f
            },
            new AssemblyStep
            {
                Title = "Mount the power supply",
                Instruction = "Slide the power supply into its bay at the back of the case, with its fan facing the vent, or facing up if the case has no bottom vent. Fasten it with four screws. Keep it unplugged from the wall.",
                Check = "All four screws are in and the power switch is off.",
                RemoveTitle = "Remove the power supply",
                RemoveInstruction = "Remove the four screws at the back, then slide the power supply out. Never open the power supply itself. It can hold a dangerous charge.",
                Parts = new[] { PartId.PowerSupply }, Focus = LowCaseView, Distance = 11f
            },
            new AssemblyStep
            {
                Title = "Mount the motherboard",
                Instruction = "Lower the motherboard into the case at a slight angle so its ports fit the I/O shield. Line it up with the standoffs and fasten the screws. Make them snug, not tight.",
                Check = "The ports show through the back and the board does not move.",
                RemoveTitle = "Remove the motherboard",
                RemoveInstruction = "Remove the screws, slide the board away from the I/O shield, and lift it out by its edges.",
                Parts = new[] { PartId.Motherboard }, Focus = new Vector3(-2.0f, 0.6f, 0f), Distance = 13f
            },
            new AssemblyStep
            {
                Title = "Install the SSD",
                Instruction = "Slide the solid state drive into its tray in the drive bay and fasten it. The operating system usually goes on this drive because it is much faster than a hard disk.",
                Check = "The drive is secure and its connectors can be reached.",
                RemoveTitle = "Remove the SSD",
                RemoveInstruction = "Take out the screws and slide the drive out of its tray.",
                Parts = new[] { PartId.Ssd }, Focus = LowCaseView, Distance = 11f
            },
            new AssemblyStep
            {
                Title = "Install the HDD",
                Instruction = "Slide the hard disk drive into the larger bay and fasten it on both sides. It has spinning disks, so a loose drive makes noise and can fail.",
                Check = "The drive is tight and does not shake.",
                RemoveTitle = "Remove the HDD",
                RemoveInstruction = "Take out the screws and slide the drive out. Handle it gently because the disks inside can be damaged by a drop.",
                Parts = new[] { PartId.Hdd }, Focus = LowCaseView, Distance = 11f
            },
            new AssemblyStep
            {
                Title = "Install the graphics card",
                Instruction = "Remove the slot cover at the back of the case. Press the card into the long PCI Express slot until the clip clicks, then screw its bracket to the case. Other expansion cards are installed the same way.",
                Check = "The card is level and its bracket is screwed in.",
                RemoveTitle = "Remove the graphics card",
                RemoveInstruction = "Remove the bracket screw, press the slot clip, and pull the card straight out.",
                Parts = new[] { PartId.GraphicsCard }, Focus = CaseView, Distance = 9.0f
            },
            new AssemblyStep
            {
                Title = "Connect the cables",
                Instruction = "Connect the 24-pin motherboard cable, the CPU power cable, the graphics card power cable, and the SATA power and data cables of both drives. Then connect the small front panel wires using the motherboard manual.",
                Check = "Every plug is fully in, and no cable touches a fan.",
                RemoveTitle = "Disconnect the cables",
                RemoveInstruction = "Press the clip on each plug and pull the plug, not the wires. Take a photo first so you remember where each cable goes.",
                Parts = new[] { PartId.Cables }, Focus = CaseView, Distance = 10f
            },
            new AssemblyStep
            {
                Title = "Close the case",
                Instruction = "Look inside once more for loose screws or tools. Slide the side panel on and fasten it.",
                Check = "The panel is closed and nothing rattles inside.",
                RemoveTitle = "Open the case",
                RemoveInstruction = "Remove the screws at the back and slide the side panel off. Touch bare metal on the case first to release static.",
                Parts = new[] { PartId.SidePanel }, Focus = new Vector3(0.8f, 0f, 0f), Distance = 11f
            },
            new AssemblyStep
            {
                Title = "Connect the peripherals",
                Instruction = "Plug the monitor into the graphics card, not the motherboard. Connect the keyboard and mouse to the USB ports, then connect the power cords.",
                Check = "The monitor cable is on the graphics card and all plugs are firm.",
                RemoveTitle = "Disconnect the peripherals",
                RemoveInstruction = "Unplug the monitor, keyboard, and mouse from the back of the PC.",
                Parts = new[] { PartId.Peripherals }, Focus = new Vector3(2.8f, -0.2f, 0f), Distance = 15.5f
            },
            new AssemblyStep
            {
                Title = "Test the PC",
                Instruction = "Switch on the power supply and press the power button. The fans should spin and the monitor should show the BIOS/UEFI screen. Check that it lists the CPU, the RAM, and both drives. No display? Turn it off, unplug it, and check the RAM, graphics card, and power cables first.",
                RemoveTitle = "Shut down and unplug",
                RemoveInstruction = "Shut down the PC properly, switch off the power supply, and unplug the power cord. Hold the power button for a few seconds to release leftover power, and wear your anti-static strap.",
                Focus = new Vector3(2.8f, -0.2f, 0f), Distance = 15.5f
            }
        };

        public static PartInfo Find(PartId id)
        {
            foreach (PartInfo part in Parts)
            {
                if (part.Id == id) return part;
            }
            return null;
        }

        // ---------- Parts ----------

        private static PartInfo BuildCase()
        {
            PartInfo p = NewPart(PartId.Case, "System unit case",
                "The metal box that holds and protects every part. It has mounting points for the motherboard, bays for the drives, and openings that let cool air flow through.",
                new Vector3(0f, 1.5f, 0f), new Vector3(0f, 0.6f, 0f));
            Box(p, 0f, 0f, 0.95f, 4.2f, 4.4f, 0.06f, DarkSteel);
            Box(p, 0f, 2.2f, 0f, 4.28f, 0.08f, 1.96f, Steel);
            Box(p, 0f, -2.2f, 0f, 4.28f, 0.08f, 1.96f, Steel);
            Box(p, 2.1f, 0f, 0f, 0.08f, 4.4f, 1.96f, Steel);
            Box(p, -2.1f, 0f, 0f, 0.08f, 4.4f, 1.96f, Steel);
            Box(p, 2.16f, 1.75f, -0.6f, 0.06f, 0.2f, 0.2f, Blue);
            // Drive bay
            Box(p, 1.4f, -1.88f, 0.1f, 1.2f, 0.04f, 1.6f, Steel);
            Box(p, 1.4f, -1.2f, 0.1f, 1.2f, 0.04f, 1.6f, Steel);
            Box(p, 0.8f, -1.54f, 0.86f, 0.04f, 0.72f, 0.08f, Steel);
            // Feet
            foreach (float x in new[] { -1.7f, 1.7f })
            {
                Box(p, x, -2.3f, -0.7f, 0.4f, 0.12f, 0.25f, Black);
                Box(p, x, -2.3f, 0.7f, 0.4f, 0.12f, 0.25f, Black);
            }
            return p;
        }

        private static PartInfo BuildMotherboard()
        {
            PartInfo p = NewPart(PartId.Motherboard, "Motherboard",
                "The main circuit board. Every other part connects to it, and it lets them send data and share power. It holds the CPU socket, RAM slots, expansion slots, and the ports at the back of the PC.",
                new Vector3(-4.2f, 0f, -0.5f), new Vector3(0f, 0f, -2.6f));
            Box(p, -0.75f, 0.55f, 0.82f, 2.5f, 3.0f, 0.06f, Board);
            // CPU socket
            Box(p, -0.95f, 1.25f, 0.77f, 0.56f, 0.56f, 0.05f, Silver);
            Box(p, -0.95f, 1.25f, 0.75f, 0.44f, 0.44f, 0.04f, Black);
            // RAM slots
            foreach (float x in new[] { -0.35f, -0.22f, -0.09f, 0.04f })
            {
                Box(p, x, 1.2f, 0.75f, 0.08f, 1.42f, 0.1f, Black);
            }
            // Expansion slots
            Box(p, -1.1f, 0.1f, 0.75f, 1.2f, 0.09f, 0.1f, Grey);
            Box(p, -1.1f, -0.65f, 0.75f, 1.2f, 0.09f, 0.1f, Grey);
            // Back ports, chipset, battery
            Box(p, -1.8f, 1.3f, 0.6f, 0.35f, 1.3f, 0.38f, Silver);
            Box(p, -0.05f, -0.35f, 0.75f, 0.42f, 0.42f, 0.08f, Grey);
            Cylinder(p, -0.3f, -0.7f, 0.77f, 0.2f, 0.04f, new Vector3(90f, 0f, 0f), Silver);
            // Power, SATA and front panel connectors
            Box(p, 0.33f, 1.1f, 0.72f, 0.13f, 0.55f, 0.14f, White);
            Box(p, -1.4f, 1.95f, 0.72f, 0.3f, 0.13f, 0.14f, White);
            Box(p, 0.38f, -0.2f, 0.73f, 0.16f, 0.36f, 0.12f, Black);
            Box(p, 0.25f, -0.85f, 0.74f, 0.3f, 0.09f, 0.1f, Black);
            return p;
        }

        private static PartInfo BuildCpu()
        {
            PartInfo p = NewPart(PartId.Cpu, "CPU (processor)",
                "The brain of the computer. It runs the instructions of every program. It must match the socket on the motherboard, and it gets hot, so it always needs a cooler.",
                new Vector3(0f, 0f, -1.1f), new Vector3(0f, 0f, -0.5f));
            p.OnMotherboard = true;
            Box(p, -0.95f, 1.25f, 0.715f, 0.42f, 0.42f, 0.03f, Board);
            Box(p, -0.95f, 1.25f, 0.68f, 0.33f, 0.33f, 0.05f, Silver);
            Box(p, -1.13f, 1.07f, 0.698f, 0.04f, 0.04f, 0.01f, Gold);
            return p;
        }

        private static PartInfo BuildCooler()
        {
            PartInfo p = NewPart(PartId.Cooler, "CPU cooler",
                "Moves heat away from the CPU. The metal fins spread the heat and the fan blows it away. Thermal paste between the cooler and the CPU fills tiny gaps so heat passes better.",
                new Vector3(0f, 0f, -1.4f), new Vector3(0f, 0f, -0.6f));
            p.OnMotherboard = true;
            Box(p, -0.95f, 1.25f, 0.62f, 0.4f, 0.4f, 0.08f, Gold);
            for (int i = 0; i < 7; i++)
            {
                Box(p, -0.95f, 0.89f + i * 0.12f, 0.4f, 0.84f, 0.05f, 0.38f, Silver);
            }
            Box(p, -0.95f, 1.25f, 0.4f, 0.12f, 0.8f, 0.34f, Silver);
            Box(p, -0.95f, 1.25f, 0.15f, 0.88f, 0.88f, 0.12f, Black);
            Cylinder(p, -0.95f, 1.25f, 0.08f, 0.78f, 0.03f, new Vector3(90f, 0f, 0f), Grey);
            foreach (float angle in new[] { 0f, 45f, 90f, 135f })
            {
                AddShape(p, PrimitiveType.Cube, new Vector3(-0.95f, 1.25f, 0.055f),
                    new Vector3(0.72f, 0.09f, 0.02f), new Vector3(0f, 0f, angle), Black);
            }
            Cylinder(p, -0.95f, 1.25f, 0.045f, 0.24f, 0.04f, new Vector3(90f, 0f, 0f), Blue);
            return p;
        }

        private static PartInfo BuildRam()
        {
            PartInfo p = NewPart(PartId.Ram, "RAM (memory)",
                "Short-term memory. It holds the programs and files you are using right now so the CPU can reach them quickly. It is cleared when the PC turns off. Its type, such as DDR4 or DDR5, must match the motherboard.",
                new Vector3(0f, 0f, -1.2f), new Vector3(0f, 0f, -0.5f));
            p.OnMotherboard = true;
            foreach (float x in new[] { -0.22f, 0.04f })
            {
                Box(p, x, 1.2f, 0.56f, 0.03f, 1.3f, 0.34f, Board);
                Box(p, x, 1.2f, 0.53f, 0.06f, 1.24f, 0.24f, Blue);
                Box(p, x, 1.2f, 0.72f, 0.032f, 1.22f, 0.03f, Gold);
            }
            return p;
        }

        private static PartInfo BuildPowerSupply()
        {
            PartInfo p = NewPart(PartId.PowerSupply, "Power supply unit (PSU)",
                "Changes the AC power from the wall into the low DC voltages the parts use. Its wattage must be enough for the whole PC, especially the graphics card.",
                new Vector3(0f, 0f, -2.6f), new Vector3(0f, 0f, -1.4f));
            Box(p, -1.35f, -1.68f, 0.1f, 1.4f, 0.9f, 1.5f, Black);
            Box(p, -1.35f, -1.68f, -0.66f, 1.0f, 0.5f, 0.02f, Yellow);
            Box(p, -1.35f, -1.6f, -0.675f, 0.8f, 0.08f, 0.01f, Black);
            Box(p, -1.35f, -1.76f, -0.675f, 0.6f, 0.05f, 0.01f, Black);
            Cylinder(p, -1.35f, -1.23f, 0.1f, 1.15f, 0.02f, Vector3.zero, Grey);
            Cylinder(p, -1.35f, -1.22f, 0.1f, 0.35f, 0.02f, Vector3.zero, Black);
            return p;
        }

        private static PartInfo BuildSsd()
        {
            PartInfo p = NewPart(PartId.Ssd, "Solid state drive (SSD)",
                "Long-term storage with no moving parts. It keeps the operating system, programs, and files even when the PC is off. It is much faster than a hard disk drive.",
                new Vector3(0f, 0f, -2.4f), new Vector3(0f, 0f, -1.4f));
            Box(p, 1.4f, -1.12f, 0.1f, 0.7f, 0.1f, 1.0f, Grey);
            Box(p, 1.4f, -1.065f, 0.05f, 0.5f, 0.012f, 0.6f, Blue);
            Box(p, 1.4f, -1.12f, -0.405f, 0.5f, 0.05f, 0.012f, Blue);
            return p;
        }

        private static PartInfo BuildHdd()
        {
            PartInfo p = NewPart(PartId.Hdd, "Hard disk drive (HDD)",
                "Long-term storage that saves data on spinning magnetic disks. It is slower than an SSD but gives more space for less money, so it is good for large files and backups.",
                new Vector3(0f, 0f, -2.6f), new Vector3(0f, 0f, -1.6f));
            Box(p, 1.4f, -1.71f, 0.1f, 1.0f, 0.28f, 1.45f, Silver);
            Box(p, 1.4f, -1.565f, 0.15f, 0.8f, 0.012f, 0.9f, White);
            Box(p, 1.4f, -1.71f, -0.63f, 0.8f, 0.16f, 0.012f, White);
            return p;
        }

        private static PartInfo BuildGraphicsCard()
        {
            PartInfo p = NewPart(PartId.GraphicsCard, "Graphics card (GPU)",
                "Creates the images you see on the monitor. It is an expansion card, which means it adds a function through a slot on the motherboard. Sound cards and network cards are installed the same way.",
                new Vector3(0f, 0f, -2.4f), new Vector3(0f, 0f, -1.4f));
            Box(p, -0.85f, 0.1f, 0.18f, 2.2f, 0.04f, 1.05f, Board);
            Box(p, -1.1f, 0.1f, 0.72f, 1.1f, 0.035f, 0.06f, Gold);
            Box(p, -0.85f, -0.1f, 0.14f, 2.2f, 0.32f, 0.92f, Black);
            Box(p, -0.85f, -0.06f, -0.33f, 1.5f, 0.07f, 0.02f, Red);
            foreach (float x in new[] { -1.4f, -0.3f })
            {
                Cylinder(p, x, -0.265f, 0.14f, 0.8f, 0.02f, Vector3.zero, Grey);
                Cylinder(p, x, -0.28f, 0.14f, 0.26f, 0.02f, Vector3.zero, Red);
            }
            Box(p, -1.98f, -0.05f, 0.18f, 0.04f, 0.5f, 1.05f, Silver);
            return p;
        }

        private static PartInfo BuildCables()
        {
            PartInfo p = NewPart(PartId.Cables, "Cables and connectors",
                "Power cables carry electricity from the power supply. Data cables carry information between the drives and the motherboard. Connectors are shaped so they fit only one way.",
                new Vector3(0f, 0f, -2.2f), new Vector3(0f, 0f, -1.1f));
            // 24-pin motherboard power
            Cable(p, 0.12f, Yellow, V(-0.65f, -1.4f, 0.4f), V(0.62f, -1.4f, 0.45f), V(0.62f, 1.1f, 0.45f), V(0.33f, 1.1f, 0.6f));
            Box(p, 0.33f, 1.1f, 0.6f, 0.14f, 0.5f, 0.12f, White);
            // CPU power
            Cable(p, 0.08f, Yellow, V(-0.65f, -1.55f, 0.6f), V(0.8f, -1.55f, 0.6f), V(0.8f, 2.08f, 0.6f), V(-1.4f, 2.08f, 0.6f), V(-1.4f, 1.95f, 0.6f));
            Box(p, -1.4f, 1.95f, 0.6f, 0.28f, 0.14f, 0.12f, White);
            // Graphics card power
            Cable(p, 0.08f, Yellow, V(-0.65f, -1.7f, 0f), V(0.45f, -1.7f, 0f), V(0.45f, -0.05f, 0f), V(0.25f, -0.05f, 0f));
            // SATA power to both drives
            Cable(p, 0.06f, Black, V(-0.65f, -1.85f, -0.2f), V(0.7f, -1.85f, -0.2f), V(0.7f, -1.12f, -0.2f), V(1.05f, -1.12f, -0.2f));
            Cable(p, 0.06f, Black, V(0.7f, -1.7f, -0.2f), V(0.9f, -1.7f, -0.2f));
            // SATA data to both drives
            Cable(p, 0.05f, Red, V(0.42f, -0.12f, 0.64f), V(1.0f, -0.12f, 0.3f), V(1.0f, -1.12f, 0.3f), V(1.05f, -1.12f, 0.3f));
            Cable(p, 0.05f, Red, V(0.42f, -0.3f, 0.64f), V(0.88f, -0.3f, 0.2f), V(0.88f, -1.7f, 0.2f), V(0.95f, -1.7f, 0.2f));
            // Front panel wires
            Cable(p, 0.04f, Blue, V(0.25f, -0.85f, 0.66f), V(1.95f, -0.85f, 0.5f), V(1.95f, 1.75f, -0.4f), V(2.05f, 1.75f, -0.6f));
            return p;
        }

        private static PartInfo BuildSidePanel()
        {
            PartInfo p = NewPart(PartId.SidePanel, "Side panel",
                "The removable cover of the case. It keeps dust out and helps air flow in the right direction.",
                new Vector3(2.4f, 0f, -0.6f), new Vector3(1.2f, 0f, -0.1f));
            Box(p, 0f, 0f, -1.02f, 4.24f, 4.4f, 0.05f, Steel);
            Box(p, 1.75f, 0f, -1.055f, 0.1f, 1.0f, 0.03f, DarkSteel);
            return p;
        }

        private static PartInfo BuildPeripherals()
        {
            PartInfo p = NewPart(PartId.Peripherals, "Peripherals",
                "Devices you connect to the outside of the PC. The keyboard and mouse are input devices because they send your actions to the PC. The monitor is an output device because it shows the results.",
                new Vector3(1.4f, 0f, 0f), new Vector3(0.6f, 0f, 0f));
            // Monitor
            Box(p, 5.0f, 0.5f, 0.3f, 4.2f, 2.5f, 0.12f, Black);
            Box(p, 5.0f, 0.5f, 0.23f, 3.95f, 2.25f, 0.03f, Blue);
            Box(p, 5.0f, -1.4f, 0.4f, 0.3f, 1.6f, 0.12f, Grey);
            Box(p, 5.0f, -2.28f, 0.3f, 1.6f, 0.08f, 1.0f, Grey);
            // Keyboard
            Box(p, 4.4f, -2.28f, -1.6f, 3.0f, 0.1f, 1.0f, Black);
            for (int row = 0; row < 4; row++)
            {
                Box(p, 4.4f, -2.21f, -1.95f + row * 0.23f, 2.8f, 0.05f, 0.17f, White);
            }
            // Mouse
            Box(p, 6.6f, -2.24f, -1.6f, 0.42f, 0.18f, 0.7f, Black);
            Box(p, 6.6f, -2.14f, -1.4f, 0.06f, 0.05f, 0.18f, Blue);
            // Monitor cable
            Cable(p, 0.08f, Black, V(-2.12f, -0.05f, 0.2f), V(-2.4f, -0.05f, 1.3f), V(5.0f, -0.05f, 1.3f), V(5.0f, 0.3f, 0.36f));
            return p;
        }

        // ---------- Helpers ----------

        private static PartInfo NewPart(PartId id, string name, string description, Vector3 start, Vector3 approach)
        {
            return new PartInfo { Id = id, Name = name, Description = description, StartOffset = start, ApproachOffset = approach };
        }

        private static void Box(PartInfo part, float x, float y, float z, float width, float height, float depth, Color color)
        {
            AddShape(part, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(width, height, depth), Vector3.zero, color);
        }

        private static void Cylinder(PartInfo part, float x, float y, float z, float diameter, float length, Vector3 rotation, Color color)
        {
            // Unity's cylinder is 2 units tall, so the length is halved.
            AddShape(part, PrimitiveType.Cylinder, new Vector3(x, y, z), new Vector3(diameter, length / 2f, diameter), rotation, color);
        }

        private static void Cable(PartInfo part, float thickness, Color color, params Vector3[] points)
        {
            for (int i = 0; i < points.Length - 1; i++)
            {
                part.Shapes.Add(new Shape
                {
                    Type = PrimitiveType.Cube, Position = points[i], End = points[i + 1],
                    Size = new Vector3(thickness, thickness, thickness), Color = color, IsCable = true
                });
            }
        }

        private static void AddShape(PartInfo part, PrimitiveType type, Vector3 position, Vector3 size, Vector3 rotation, Color color)
        {
            part.Shapes.Add(new Shape { Type = type, Position = position, Size = size, Rotation = rotation, Color = color });
        }

        private static Vector3 V(float x, float y, float z)
        {
            return new Vector3(x, y, z);
        }

        private static Color Rgb(int r, int g, int b)
        {
            return new Color(r / 255f, g / 255f, b / 255f);
        }
    }
}
