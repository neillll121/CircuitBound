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

        private static readonly QuizQuestion[] FileSharing =
        {
            Ask("Peer-to-peer", "What describes a peer-to-peer network?",
                "Each computer can share its own files with the others.", "One server controls all the files and users.", "It works only with an internet connection.", "Only one computer is allowed to open files.",
                "In a peer-to-peer network, all computers are equal and there is no central server."),
            Ask("Peer-to-peer", "Your groupmate's shared folder worked yesterday, but today their PC is turned off. What happens?",
                "The folder cannot be opened until that PC is on.", "The switch keeps a copy that you can open.", "The folder moves to your PC.", "You can open the folder but not save in it.",
                "In a peer-to-peer network, the files stay on the owner's PC, so that PC must be on."),
            Ask("Server", "Why would a school with many students use a file server?",
                "Files, users, and permissions are managed in one place.", "Students no longer need user accounts.", "A server never needs a backup.", "The PCs no longer need network cables or Wi-Fi.",
                "One place to manage is easier than setting permissions on every PC. A server still needs accounts and backups."),
            Ask("Shared folders", "The PC named LAB-PC1 shares a folder named Notes. Which address opens it?",
                @"\\LAB-PC1\Notes", @"\\Notes\LAB-PC1", @"C:\LAB-PC1\Notes", "www.LAB-PC1.com/Notes",
                "A UNC path starts with two backslashes, then the computer name, then the shared folder name."),
            Ask("Access levels", "Students must open the lesson files but must not edit or delete them. Which access level should they get?",
                "Read", "Change", "Full Control", "No access",
                "Read lets users open and copy files, but not edit or delete them."),
            Ask("Access levels", "What can a user with Full Control do that a user with Change cannot?",
                "Edit the permissions", "Open the files", "Add new files", "Delete files",
                "Change already covers opening, adding, editing, and deleting files. Full Control adds the permissions."),
            Ask("Users and groups", "Ten new students need the same access as the rest of the class. What is the best way to do it?",
                "Add their accounts to the Students group.", "Give them the administrator password.", "Give Full Control to Everyone.", "Let them share one account.",
                "The group already has the right permissions, so the new members get the same access."),
            Ask("Permissions", "A folder has Change in its share permissions and Read in its NTFS permissions. What can a user do over the network?",
                "Only read the files", "Edit the files", "Edit the permissions", "Nothing at all",
                "Windows checks both sets over the network, and the stricter one applies."),
            Ask("Network policies", "Which policy stops a person from guessing a password again and again?",
                "Account lockout", "Password expiry", "File and printer sharing", "Network discovery",
                "Account lockout blocks the account after a set number of wrong passwords."),
            Ask("Troubleshooting", "Everyone can ping the server, but nobody can open its shared folders. What should you check first?",
                "The file sharing service on the server", "The cable of one student PC", "The monitor of the server", "The internet connection",
                "A successful ping means the network connection works. Since everyone is affected, check the service on the server.")
        };

        private static readonly QuizQuestion[] NetworkSim =
        {
            Ask("Network types", "The PCs in one computer lab are connected to each other. What type of network is this?",
                "LAN", "WAN", "MAN", "PAN",
                "A LAN covers a small area, such as a room or a building."),
            Ask("Topologies", "In a star network, the cable of one PC breaks. What happens?",
                "Only that PC loses its connection.", "The whole network stops.", "The two nearest PCs stop.", "The switch turns off.",
                "Each PC in a star has its own cable to the switch."),
            Ask("IPv4 classes", "To which class does the address 172.16.5.20 belong?",
                "Class B", "Class A", "Class C", "Class D",
                "The first number of a class B address is from 128 to 191."),
            Ask("Private addresses", "Which of these is a private IP address?",
                "10.5.0.8", "8.8.8.8", "172.32.0.1", "192.169.1.1",
                "Private ranges are 10.x.x.x, 172.16 to 172.31, and 192.168.x.x."),
            Ask("Static and dynamic addresses", "Which device should usually have a static address?",
                "A network printer", "A visitor's phone", "A student's laptop", "A borrowed tablet",
                "Other devices must always find the printer at the same address."),
            Ask("DHCP", "ipconfig shows an address that starts with 169.254. What is the most likely cause?",
                "The PC got no answer from a DHCP server.", "The DNS server is wrong.", "The PC has a public address.", "The website is offline.",
                "Windows gives itself a 169.254 address when DHCP does not answer."),
            Ask("DNS", "You can ping 8.8.8.8, but www.example.com does not open on any PC. What should you check first?",
                "The DNS settings", "The network cables", "The subnet mask", "The power supply",
                "The ping shows that the connection works. Only finding addresses by name fails."),
            Ask("Default gateway", "A PC can ping the other PCs in its room, but nothing outside. Which setting should you check first?",
                "The default gateway", "The computer name", "The screen resolution", "The shared folders",
                "Data for other networks must go through the default gateway, which is the router."),
            Ask("Subnetting", "How many usable device addresses does a /25 network have?",
                "126", "128", "254", "62",
                "A /25 has 128 addresses. The network address and the broadcast address cannot be used by devices."),
            Ask("Network commands", "Which command tests if another device answers?",
                "ping", "ipconfig", "nslookup", "ipconfig /renew",
                "ping sends small packets to a device and waits for its replies.")
        };

        public static QuizQuestion[] GetQuestions(LearningModule module)
        {
            switch (module)
            {
                case LearningModule.PCAssembly: return PCAssembly;
                case LearningModule.FileSharing: return FileSharing;
                case LearningModule.NetworkSim: return NetworkSim;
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
