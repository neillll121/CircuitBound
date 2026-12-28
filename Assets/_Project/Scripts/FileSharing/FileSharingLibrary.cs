using CircuitBound.Core;
using CircuitBound.PCAssembly;
using UnityEngine;

namespace CircuitBound.FileSharing
{
    public enum NetPartId
    {
        None,
        // Peer-to-peer network
        AnaPc, BenPc, PeerSwitch, PeerCables, GroupFolder, GroupShare,
        // Server-based network
        InstructorPc, StudentPc, GuestPc, ClassSwitch, Server, ClassCables, LessonsFolder, SubmissionsFolder,
        // Shown only in the Learn tab
        CableModel, Router, InstructorUser, StudentUser, GuestUser, ReadFolder, ChangeFolder, FullFolder, PolicyList,
        // Data that moves between devices
        RequestPacket, FilePacket, BlockedPacket
    }

    // A device, folder or packet. It is drawn the same way as the parts of the PC Assembly module.
    public class NetPartInfo : PartInfo
    {
        public NetPartId NetId;
        public bool HasLabel;
        public bool LabelBelow;
        public Vector3 RoutePoint;      // Where a packet starts or stops at this device.
    }

    // One page of the Learn tab.
    public class NetTopic
    {
        public string Title;
        public string Text;
        public string Card;             // The AR card that opens this page. Empty when it has none.
        public NetPartId[] Shown;
    }

    // One step of a guided activity. A step with Choices waits for the correct answer.
    public class NetStep
    {
        public string Title;
        public string Instruction;
        public string Done;                 // Shown after the step is finished.
        public string Action;               // Text of the orange button. Not used when there are Choices.
        public NetPartId[] Adds = new NetPartId[0];

        public string[] Choices = new string[0];    // Two or three short answers.
        public int Correct;                         // Position of the correct answer. The first one is 0.
        public string[] WrongNotes;                 // One note per choice. The correct one stays empty.

        public NetPartId[] Route = new NetPartId[0];    // The devices a packet passes through.
        public NetPartId Sends;                         // The packet that travels along the route.
        public NetPartId Returns;                       // The packet that comes back, if any.
    }

    public class NetActivity
    {
        public Activity Id;
        public string Card;             // The AR card that opens this activity.
        public NetPartId[] Devices;
        public NetStep[] Steps;
        public Vector3 Focus;
        public float Distance;
        public string FinishedTitle;
        public string FinishedText;
        public string FinishedAction;
    }

    // All lesson content for the File Sharing module. Edit the texts here.
    // The @ before a text lets it contain network addresses such as \\ANAPC\GroupProject.
    public static class FileSharingLibrary
    {
        private static readonly Color Black = Rgb(38, 41, 48);
        private static readonly Color DarkSteel = Rgb(74, 82, 98);
        private static readonly Color Steel = Rgb(120, 130, 146);
        private static readonly Color Silver = Rgb(196, 202, 210);
        private static readonly Color White = Rgb(232, 235, 240);
        private static readonly Color Blue = Rgb(58, 128, 220);
        private static readonly Color Green = Rgb(52, 178, 110);
        private static readonly Color Orange = Rgb(226, 132, 48);
        private static readonly Color Red = Rgb(214, 62, 62);
        private static readonly Color Yellow = Rgb(236, 196, 62);

        // ---------- Learn tab ----------

        public static readonly NetTopic[] Topics =
        {
            Topic("Computer", "Computer",
                "A computer on a network can share its own files and open files that others share. Each one needs its own computer name and IP address so the other devices can find it.",
                NetPartId.AnaPc),
            Topic("Network cable", "NetworkCable",
                "An Ethernet cable carries data between devices. Each end has an RJ45 plug that clicks into a network port. When a shared folder cannot be opened, a loose cable is one of the first things to check.",
                NetPartId.CableModel),
            Topic("Switch", "Switch",
                "A switch connects the devices in one local network. It learns which device is on each port, then sends data only to the port that needs it.",
                NetPartId.PeerSwitch),
            Topic("Router", "Router",
                "A router connects different networks, such as a school network and the internet. Computers in the same local network can share files through a switch, even without internet.",
                NetPartId.Router),
            Topic("Shared folder", "SharedFolder",
                @"A shared folder can be opened by other users over the network. Its address is called a UNC path and is written as \\COMPUTER\Folder, for example \\ANAPC\GroupProject. Everything inside the folder is shared too, so never share a whole drive.",
                NetPartId.GroupFolder, NetPartId.GroupShare),
            Topic("Peer-to-peer network", "",
                "All computers are equal. Each one can share its own folders and open the folders of others. It is cheap and easy for a few computers. The weak points: every owner manages access on their own PC, and a shared folder is not available when its PC is off.",
                NetPartId.AnaPc, NetPartId.BenPc, NetPartId.PeerSwitch, NetPartId.PeerCables),
            Topic("File server", "FileServer",
                "A server is a computer that provides something to other computers. A file server stores shared files for many users. It usually stays on all day, so the files are available even when the other PCs are off.",
                NetPartId.Server),
            Topic("Server-based network", "",
                "The shared files, users, and permissions are managed in one place, the server. This is easier to control and back up when there are many users. It costs more, and if the server stops, nobody can open its files.",
                NetPartId.InstructorPc, NetPartId.StudentPc, NetPartId.GuestPc, NetPartId.ClassSwitch, NetPartId.Server, NetPartId.ClassCables),
            Topic("Users and groups", "Users",
                "A user account tells the computer who you are, using a username and password. A group holds users who need the same access. Give permissions to the group, not to each person. A new student who joins the Students group gets the right access at once.",
                NetPartId.InstructorUser, NetPartId.StudentUser, NetPartId.GuestUser),
            Topic("User access levels", "AccessLevels",
                "<b>Read:</b> open and copy files.\n<b>Change:</b> Read, plus add, edit, and delete files.\n<b>Full Control:</b> Change, plus edit the permissions.\nGive people only the level they need. This rule is called least privilege.",
                NetPartId.ReadFolder, NetPartId.ChangeFolder, NetPartId.FullFolder),
            Topic("Two sets of permissions", "",
                "Over the network, Windows checks the share permissions and the folder's own NTFS permissions. The stricter result applies. If the share allows Change but NTFS allows only Read, the user can only read. A person using that PC directly is checked by NTFS only.",
                NetPartId.GroupFolder, NetPartId.GroupShare),
            Topic("Network policies", "Policies",
                "Policies are rules that an administrator sets for the users or computers. Examples are the shortest password allowed, locking an account after several wrong passwords, and who may log on to the server.",
                NetPartId.PolicyList),
            Topic("Network services", "",
                "A service is a program that runs in the background and answers requests from other computers. Windows shares files through a service named Server, using a protocol called SMB. Other examples are DHCP, which gives out IP addresses, and DNS, which matches names to IP addresses.",
                NetPartId.Server)
        };

        // ---------- Peer-to-peer activity ----------

        public static readonly NetActivity PeerToPeer = new NetActivity
        {
            Id = Activity.PeerToPeer, Card = "PeerToPeer",
            Devices = new[] { NetPartId.AnaPc, NetPartId.BenPc, NetPartId.PeerSwitch },
            Focus = new Vector3(0f, 0.95f, 0f), Distance = 11.5f,
            FinishedTitle = "Peer-to-peer sharing works",
            FinishedText = "You shared a folder between two PCs and gave the right access. Next, do the same for a whole class with a server.",
            FinishedAction = "Start the server activity",
            Steps = new[]
            {
                new NetStep
                {
                    Title = "Connect the computers",
                    Instruction = "Ana and Ben are groupmates. The project files are on Ana's PC, and Ben needs them. There is no server, so they will use peer-to-peer sharing. Connect both PCs to the switch.",
                    Action = "Connect", Adds = new[] { NetPartId.PeerCables },
                    Done = "Connected. Both PCs are now in the same local network. On a real switch, check that the port lights are on."
                },
                new NetStep
                {
                    Title = "Choose the network profile",
                    Instruction = "Windows on Ana's PC needs a network profile. Ana trusts this network and wants to share files. Which profile fits?",
                    Choices = new[] { "Public", "Private" }, Correct = 1,
                    WrongNotes = new[] { "Public hides the PC from others. Use it in places like a cafe or an airport.", "" },
                    Done = "Private is for networks you trust, such as home or a small office. Windows can then let other PCs find this one."
                },
                new NetStep
                {
                    Title = "Turn on file sharing",
                    Instruction = "On Ana's PC, open Advanced sharing settings. Turn on network discovery so the PCs can find each other. Then turn on file and printer sharing so shared folders can be opened.",
                    Action = "Turn on",
                    Done = "Both settings are on. Ana's PC is ready to share, but nothing is shared yet."
                },
                new NetStep
                {
                    Title = "Share the folder",
                    Instruction = "Create a folder named GroupProject on Ana's PC. Right-click it, then open Properties, Sharing, and Advanced Sharing. Tick \"Share this folder\".",
                    Action = "Share folder", Adds = new[] { NetPartId.GroupFolder, NetPartId.GroupShare },
                    Done = @"The folder is shared. Its network address is \\ANAPC\GroupProject."
                },
                new NetStep
                {
                    Title = "Set Ben's access level",
                    Instruction = "Ben only needs to read the draft for now and must not edit it. Which access level should Ana give?",
                    Choices = new[] { "Read", "Change", "Full Control" }, Correct = 0,
                    WrongNotes = new[] { "", "With Change, Ben could edit or delete the draft.", "With Full Control, Ben could edit the files and even the permissions." },
                    Done = "Ben has Read access. Ana also removes Everyone from the list, so only the people Ana chose can open the folder."
                },
                new NetStep
                {
                    Title = "Open the folder from Ben's PC",
                    Instruction = @"On Ben's PC, press Windows + R and type \\ANAPC\GroupProject. Ben signs in with a user account that Ana made on Ana's PC.",
                    Action = "Open folder",
                    Route = new[] { NetPartId.BenPc, NetPartId.PeerSwitch, NetPartId.AnaPc },
                    Sends = NetPartId.RequestPacket, Returns = NetPartId.FilePacket,
                    Done = "It works. The request went through the switch to Ana's PC, and the file came back. Ben can read it."
                },
                new NetStep
                {
                    Title = "Ben tries to edit the file",
                    Instruction = "Ben finds a wrong date in the draft, corrects it, and tries to save the file in Ana's folder. Watch what happens.",
                    Action = "Save file",
                    Route = new[] { NetPartId.BenPc, NetPartId.PeerSwitch, NetPartId.AnaPc },
                    Sends = NetPartId.FilePacket, Returns = NetPartId.BlockedPacket,
                    Done = "Access denied. Read lets Ben open the file, but not save changes in the shared folder."
                },
                new NetStep
                {
                    Title = "Update Ben's access level",
                    Instruction = "Ana now wants Ben to edit the files too, but not the folder's permissions. Which level should Ana give?",
                    Choices = new[] { "Read", "Change", "Full Control" }, Correct = 1,
                    WrongNotes = new[] { "Ben already has Read, and saving was blocked.", "", "Full Control also lets Ben edit the permissions. That is more than Ben needs." },
                    Done = "Ben now has Change access. The folder's NTFS permissions must allow it too, because the stricter one applies."
                },
                new NetStep
                {
                    Title = "Save the file again",
                    Instruction = "Ben tries to save the corrected draft again. This time the access level is Change.",
                    Action = "Save file",
                    Route = new[] { NetPartId.BenPc, NetPartId.PeerSwitch, NetPartId.AnaPc },
                    Sends = NetPartId.FilePacket,
                    Done = "Saved. The new version is now in the GroupProject folder on Ana's PC."
                },
                new NetStep
                {
                    Title = "Find the problem",
                    Instruction = "The next day, Ben cannot open GroupProject. Ben's cable is fine, and nobody changed the permissions. What is the most likely cause?",
                    Choices = new[] { "Ben has no internet", "The file is too old", "Ana's PC is off" }, Correct = 2,
                    WrongNotes = new[] { "Sharing inside a local network does not need internet.", "The age of a file does not stop it from opening.", "" },
                    Done = "In a peer-to-peer network, the files stay on the owner's PC. When that PC is off, its shared folders are not available."
                }
            }
        };

        // ---------- Shared server activity ----------

        public static readonly NetActivity SharedServer = new NetActivity
        {
            Id = Activity.SharedServer, Card = "ClassServer",
            Devices = new[] { NetPartId.InstructorPc, NetPartId.StudentPc, NetPartId.GuestPc, NetPartId.ClassSwitch, NetPartId.Server },
            Focus = new Vector3(0.1f, 1.1f, 0.6f), Distance = 13.5f,
            FinishedTitle = "The class server is ready",
            FinishedText = "You set up shared folders, groups, and access levels, then solved two problems. Next, test yourself with the quiz.",
            FinishedAction = "Take the quiz",
            Steps = new[]
            {
                new NetStep
                {
                    Title = "Connect the server",
                    Instruction = "A class of 40 students needs the same files every day. Peer-to-peer sharing would be hard to manage, so the school uses a file server. Connect the server and the PCs to the switch.",
                    Action = "Connect", Adds = new[] { NetPartId.ClassCables },
                    Done = "Connected. Every PC can now reach the server through the switch."
                },
                new NetStep
                {
                    Title = "Plan the user access",
                    Instruction = "All 40 students need the same access to the server. What is the best way to give it?",
                    Choices = new[] { "One shared login", "A Students group", "40 separate rules" }, Correct = 1,
                    WrongNotes = new[] { "With one login, you cannot tell who changed or deleted a file.", "", "That is slow, and it is easy to make a mistake." },
                    Done = "Each student has an account inside the Students group. The instructor is in the Instructors group. The guest is in no group."
                },
                new NetStep
                {
                    Title = "Create the shared folders",
                    Instruction = "Create two shared folders on the server. Lessons holds the files of the instructor. Submissions is where the students pass their work.",
                    Action = "Create folders", Adds = new[] { NetPartId.LessonsFolder, NetPartId.SubmissionsFolder },
                    Done = @"The folders are shared as \\SERVER\Lessons and \\SERVER\Submissions. Remove Everyone from both permission lists."
                },
                new NetStep
                {
                    Title = "Lessons: Students group",
                    Instruction = "Students must open and copy the lessons, but they must not edit or delete them. Which level fits?",
                    Choices = new[] { "Read", "Change", "Full Control" }, Correct = 0,
                    WrongNotes = new[] { "", "With Change, any student could delete a lesson.", "With Full Control, any student could edit the permissions." },
                    Done = "The Students group can read the lessons. The files stay safe from accidental changes."
                },
                new NetStep
                {
                    Title = "Lessons: Instructors group",
                    Instruction = "Instructors add and update the lessons. Only the server administrator manages the permissions. Which level fits the instructors?",
                    Choices = new[] { "Read", "Change", "Full Control" }, Correct = 1,
                    WrongNotes = new[] { "With Read, instructors could not add a new lesson.", "", "Full Control includes editing the permissions, which is the administrator's job here." },
                    Done = "The Instructors group can add, edit, and delete lessons, but cannot edit the permissions."
                },
                new NetStep
                {
                    Title = "Submissions: Students group",
                    Instruction = "Students must save their own work in the Submissions folder. Which level lets them do that and nothing more?",
                    Choices = new[] { "Read", "Change", "Full Control" }, Correct = 1,
                    WrongNotes = new[] { "With Read, students could not save their work.", "", "Students do not need to edit the permissions." },
                    Done = "Students can now save files. In a real class, give each student a private subfolder so they cannot open each other's work."
                },
                new NetStep
                {
                    Title = "Test: open a lesson",
                    Instruction = @"Always test the permissions after you set them. Log in as a student and open a file in \\SERVER\Lessons.",
                    Action = "Open lesson",
                    Route = new[] { NetPartId.StudentPc, NetPartId.ClassSwitch, NetPartId.Server },
                    Sends = NetPartId.RequestPacket, Returns = NetPartId.FilePacket,
                    Done = "It works. The server checked the account, found Read access, and sent the file."
                },
                new NetStep
                {
                    Title = "Test: delete a lesson",
                    Instruction = "The same student tries to delete a file in Lessons. What will the server do?",
                    Choices = new[] { "Delete the file", "Block the request" }, Correct = 1,
                    WrongNotes = new[] { "The Students group has only Read access to Lessons.", "" },
                    Route = new[] { NetPartId.StudentPc, NetPartId.ClassSwitch, NetPartId.Server },
                    Sends = NetPartId.RequestPacket, Returns = NetPartId.BlockedPacket,
                    Done = "Access denied. Read does not include deleting, so the lesson is safe."
                },
                new NetStep
                {
                    Title = "Test: guest access",
                    Instruction = "The guest is not in the Instructors or Students group. Try to open Submissions from the guest PC.",
                    Action = "Open folder",
                    Route = new[] { NetPartId.GuestPc, NetPartId.ClassSwitch, NetPartId.Server },
                    Sends = NetPartId.RequestPacket, Returns = NetPartId.BlockedPacket,
                    Done = "Access denied. Being connected to the network is not enough. The user also needs permission."
                },
                new NetStep
                {
                    Title = "Fix a permission problem",
                    Instruction = "Another shared folder has Change in its share permissions but Read in its NTFS permissions. What can its users do over the network?",
                    Choices = new[] { "Only read files", "Edit the files", "Nothing at all" }, Correct = 0,
                    WrongNotes = new[] { "", "The share allows it, but NTFS does not. The stricter one applies.", "Both sets allow reading, so the users can still open the files." },
                    Done = "The stricter permission applies. To let the users edit, set the NTFS permission to Modify."
                },
                new NetStep
                {
                    Title = "Choose a network policy",
                    Instruction = "Someone keeps guessing the password of a student account. Which policy stops the guessing after a few wrong tries?",
                    Choices = new[] { "Password length", "Password expiry", "Account lockout" }, Correct = 2,
                    WrongNotes = new[] { "A longer password is harder to guess, but the person can keep trying.", "Expiry makes users change old passwords. It does not stop the guessing.", "" },
                    Done = "The account locks after the number of wrong tries you set. The student can log in again after the lockout time or when an administrator unlocks it."
                },
                new NetStep
                {
                    Title = "Check the network service",
                    Instruction = "Suddenly, nobody can open any shared folder. The server is on, and every PC can still ping it. What should you check first?",
                    Choices = new[] { "The student PCs", "The Server service", "The network cables" }, Correct = 1,
                    WrongNotes = new[] { "Everyone has the same problem, so the cause is probably on the server.", "", "The ping works, so the cables are fine." },
                    Route = new[] { NetPartId.InstructorPc, NetPartId.ClassSwitch, NetPartId.Server },
                    Sends = NetPartId.RequestPacket, Returns = NetPartId.FilePacket,
                    Done = "The Windows service named Server had stopped. You started it again, and the shared folders opened."
                }
            }
        };

        // ---------- 3D models ----------
        // The floor is at height 0. Negative Z is toward the student.

        public static readonly NetPartInfo[] Parts =
        {
            BuildPc(NetPartId.AnaPc, "Ana's PC", -3f, 0f, Blue, new Vector3(-1.7f, 0.35f, 0f)),
            BuildPc(NetPartId.BenPc, "Ben's PC", 3f, 0f, Orange, new Vector3(1.7f, 0.35f, 0f)),
            BuildSwitch(NetPartId.PeerSwitch, 0f, 0f),
            BuildPeerCables(),
            BuildFolder(NetPartId.GroupFolder, "GroupProject", -3f, 2.6f, 0f, Yellow),
            BuildShareBadge(),

            BuildPc(NetPartId.InstructorPc, "Instructor PC", -3.1f, -0.6f, Blue, new Vector3(-1.8f, 0.35f, -0.5f)),
            BuildPc(NetPartId.StudentPc, "Student PC", 3.6f, 1.9f, Green, new Vector3(2.4f, 0.35f, 1.8f)),
            BuildPc(NetPartId.GuestPc, "Guest PC", 2.2f, -2.8f, Steel, new Vector3(1.5f, 0.35f, -2.0f)),
            BuildSwitch(NetPartId.ClassSwitch, 0f, 0.6f),
            BuildServer(),
            BuildClassCables(),
            BuildFolder(NetPartId.LessonsFolder, "Lessons", -1.6f, 3.2f, 3.4f, Yellow),
            BuildFolder(NetPartId.SubmissionsFolder, "Submissions", 1.6f, 3.2f, 3.4f, Yellow),

            BuildCableModel(),
            BuildRouter(),
            BuildUser(NetPartId.InstructorUser, "Instructor", -1.7f, Blue),
            BuildUser(NetPartId.StudentUser, "Student", 0f, Green),
            BuildUser(NetPartId.GuestUser, "Guest", 1.7f, Steel),
            BuildFolder(NetPartId.ReadFolder, "Read", -1.8f, 0.6f, 0f, Green),
            BuildFolder(NetPartId.ChangeFolder, "Change", 0f, 0.6f, 0f, Yellow),
            BuildFolder(NetPartId.FullFolder, "Full Control", 1.8f, 0.6f, 0f, Red),
            BuildPolicyList(),

            BuildPacket(NetPartId.RequestPacket, "Request", Yellow),
            BuildPacket(NetPartId.FilePacket, "File", Green),
            BuildPacket(NetPartId.BlockedPacket, "Access denied", Red)
        };

        private static NetPartInfo BuildPc(NetPartId id, string name, float x, float z, Color screen, Vector3 routePoint)
        {
            NetPartInfo p = NewPart(id, name, true);
            p.LabelBelow = true;
            p.RoutePoint = routePoint;
            // System unit
            Box(p, x - 0.85f, 0.75f, z + 0.1f, 0.6f, 1.5f, 1.3f, DarkSteel);
            Box(p, x - 0.85f, 1.25f, z - 0.56f, 0.42f, 0.1f, 0.03f, Black);
            Box(p, x - 0.85f, 1.02f, z - 0.56f, 0.1f, 0.1f, 0.03f, screen);
            // Monitor
            Box(p, x + 0.4f, 1.1f, z + 0.3f, 1.7f, 1.05f, 0.1f, Black);
            Box(p, x + 0.4f, 1.1f, z + 0.24f, 1.55f, 0.9f, 0.03f, screen);
            Box(p, x + 0.4f, 0.35f, z + 0.35f, 0.16f, 0.6f, 0.08f, Steel);
            Box(p, x + 0.4f, 0.03f, z + 0.3f, 0.8f, 0.06f, 0.5f, Steel);
            // Keyboard
            Box(p, x + 0.4f, 0.04f, z - 0.4f, 1.3f, 0.07f, 0.4f, Black);
            Box(p, x + 0.4f, 0.09f, z - 0.4f, 1.2f, 0.04f, 0.3f, Silver);
            return p;
        }

        private static NetPartInfo BuildSwitch(NetPartId id, float x, float z)
        {
            NetPartInfo p = NewPart(id, "Switch", true);
            p.LabelBelow = true;
            p.RoutePoint = new Vector3(x, 0.6f, z);
            Box(p, x, 0.2f, z, 1.7f, 0.34f, 0.9f, DarkSteel);
            Box(p, x, 0.2f, z - 0.46f, 1.6f, 0.26f, 0.03f, Steel);
            for (int port = 0; port < 6; port++)
            {
                float portX = x - 0.62f + port * 0.25f;
                Box(p, portX, 0.16f, z - 0.48f, 0.16f, 0.13f, 0.03f, Black);
                Box(p, portX, 0.28f, z - 0.48f, 0.06f, 0.04f, 0.03f, Green);
            }
            return p;
        }

        private static NetPartInfo BuildServer()
        {
            NetPartInfo p = NewPart(NetPartId.Server, "Server", true);
            p.RoutePoint = new Vector3(0f, 0.35f, 2.5f);
            Box(p, 0f, 1.3f, 3.4f, 1.5f, 2.6f, 1.5f, Black);
            for (int bay = 0; bay < 5; bay++)
            {
                float y = 0.55f + bay * 0.4f;
                Box(p, 0f, y, 2.63f, 1.3f, 0.3f, 0.05f, DarkSteel);
                Box(p, -0.2f, y, 2.6f, 0.7f, 0.08f, 0.03f, Steel);
                Box(p, 0.42f, y, 2.6f, 0.08f, 0.08f, 0.03f, Green);
                Box(p, 0.55f, y, 2.6f, 0.08f, 0.08f, 0.03f, Blue);
            }
            return p;
        }

        private static NetPartInfo BuildPeerCables()
        {
            NetPartInfo p = NewPart(NetPartId.PeerCables, "Network cables", false);
            Cable(p, 0.09f, Blue, V(-1.75f, 0.06f, 0f), V(-0.85f, 0.06f, 0f));
            Cable(p, 0.09f, Blue, V(1.8f, 0.06f, 0f), V(0.85f, 0.06f, 0f));
            return p;
        }

        private static NetPartInfo BuildClassCables()
        {
            NetPartInfo p = NewPart(NetPartId.ClassCables, "Network cables", false);
            Cable(p, 0.09f, Blue, V(-1.9f, 0.06f, -0.4f), V(-0.8f, 0.06f, 0.4f));
            Cable(p, 0.09f, Blue, V(2.6f, 0.06f, 1.8f), V(0.8f, 0.06f, 0.8f));
            Cable(p, 0.09f, Blue, V(1.5f, 0.06f, -2.1f), V(0.5f, 0.06f, 0.2f));
            Cable(p, 0.09f, Blue, V(0f, 0.06f, 1.05f), V(0f, 0.06f, 2.65f));
            return p;
        }

        private static NetPartInfo BuildFolder(NetPartId id, string name, float x, float y, float z, Color color)
        {
            NetPartInfo p = NewPart(id, name, true);
            Color back = Color.Lerp(color, Color.black, 0.25f);
            Box(p, x, y, z + 0.08f, 1.1f, 0.75f, 0.05f, back);
            Box(p, x - 0.3f, y + 0.42f, z + 0.08f, 0.45f, 0.12f, 0.05f, back);
            Box(p, x, y + 0.04f, z + 0.03f, 0.98f, 0.7f, 0.03f, White);
            Box(p, x, y - 0.06f, z - 0.02f, 1.1f, 0.64f, 0.05f, color);
            return p;
        }

        // The small badge that shows a folder is shared: two people.
        private static NetPartInfo BuildShareBadge()
        {
            NetPartInfo p = NewPart(NetPartId.GroupShare, "Shared folder badge", false);
            for (int person = 0; person < 2; person++)
            {
                float x = -2.92f + person * 0.24f;
                Cylinder(p, x, 2.52f, -0.08f, 0.14f, 0.06f, new Vector3(90f, 0f, 0f), Blue);
                Box(p, x, 2.37f, -0.08f, 0.2f, 0.14f, 0.06f, Blue);
            }
            return p;
        }

        private static NetPartInfo BuildCableModel()
        {
            NetPartInfo p = NewPart(NetPartId.CableModel, "RJ45 plug", false);
            Cable(p, 0.26f, Blue, V(-2.2f, 0f, 0f), V(-0.55f, 0f, 0f));
            Box(p, -0.45f, 0f, 0f, 0.35f, 0.42f, 0.42f, DarkSteel);
            Box(p, 0.25f, 0f, 0f, 1.1f, 0.46f, 0.6f, Silver);
            Box(p, 0.15f, 0.3f, 0f, 0.8f, 0.06f, 0.2f, White);
            for (int pin = 0; pin < 8; pin++)
            {
                Box(p, 0.62f, 0.235f, -0.23f + pin * 0.066f, 0.36f, 0.03f, 0.035f, Yellow);
            }
            return p;
        }

        private static NetPartInfo BuildRouter()
        {
            NetPartInfo p = NewPart(NetPartId.Router, "Router", false);
            Box(p, 0f, 0.2f, 0f, 1.9f, 0.32f, 1.2f, White);
            Box(p, 0f, 0.2f, -0.61f, 1.8f, 0.2f, 0.03f, DarkSteel);
            for (int item = 0; item < 4; item++)
            {
                Box(p, -0.6f + item * 0.18f, 0.2f, -0.63f, 0.07f, 0.06f, 0.03f, Green);
            }
            for (int antenna = 0; antenna < 3; antenna++)
            {
                Cylinder(p, -0.8f + antenna * 0.8f, 0.95f, 0.62f, 0.09f, 1.4f, Vector3.zero, Black);
            }
            return p;
        }

        private static NetPartInfo BuildUser(NetPartId id, string name, float x, Color color)
        {
            NetPartInfo p = NewPart(id, name, true);
            p.LabelBelow = true;
            // A flat figure, like the picture of a user account
            Cylinder(p, x, 1.45f, 0f, 0.62f, 0.25f, new Vector3(90f, 0f, 0f), Silver);
            Cylinder(p, x, 0.55f, 0f, 1.1f, 0.25f, new Vector3(90f, 0f, 0f), color);
            Box(p, x, 0.28f, 0f, 1.1f, 0.55f, 0.25f, color);
            // ID card
            Box(p, x, 0.45f, -0.15f, 0.36f, 0.24f, 0.04f, White);
            return p;
        }

        private static NetPartInfo BuildPolicyList()
        {
            NetPartInfo p = NewPart(NetPartId.PolicyList, "Network policies", false);
            Box(p, 0f, 1.2f, 0.05f, 1.7f, 2.3f, 0.08f, DarkSteel);
            Box(p, 0f, 1.12f, 0f, 1.5f, 2.0f, 0.04f, White);
            Box(p, 0f, 2.25f, -0.02f, 0.6f, 0.2f, 0.12f, Steel);
            for (int rule = 0; rule < 4; rule++)
            {
                float y = 1.8f - rule * 0.45f;
                Box(p, -0.5f, y, -0.03f, 0.22f, 0.22f, 0.04f, Green);
                Box(p, 0.18f, y, -0.03f, 0.9f, 0.1f, 0.03f, Steel);
            }
            return p;
        }

        // Packets are built around the center point because they move.
        private static NetPartInfo BuildPacket(NetPartId id, string name, Color color)
        {
            NetPartInfo p = NewPart(id, name, true);
            Box(p, 0f, 0f, 0f, 0.42f, 0.42f, 0.42f, color);
            Box(p, 0f, 0f, 0f, 0.46f, 0.12f, 0.46f, White);
            return p;
        }

        // ---------- Helpers ----------

        private static NetTopic Topic(string title, string card, string text, params NetPartId[] shown)
        {
            return new NetTopic { Title = title, Card = card, Text = text, Shown = shown };
        }

        private static NetPartInfo NewPart(NetPartId id, string name, bool hasLabel)
        {
            // New parts drop into place from above.
            return new NetPartInfo { NetId = id, Name = name, HasLabel = hasLabel, StartOffset = new Vector3(0f, 1.5f, 0f) };
        }

        private static void Box(PartInfo part, float x, float y, float z, float width, float height, float depth, Color color)
        {
            part.Shapes.Add(new Shape
            {
                Type = PrimitiveType.Cube, Position = V(x, y, z), Size = V(width, height, depth), Color = color
            });
        }

        private static void Cylinder(PartInfo part, float x, float y, float z, float diameter, float length, Vector3 rotation, Color color)
        {
            // Unity's cylinder is 2 units tall, so the length is halved.
            part.Shapes.Add(new Shape
            {
                Type = PrimitiveType.Cylinder, Position = V(x, y, z), Size = V(diameter, length / 2f, diameter), Rotation = rotation, Color = color
            });
        }

        private static void Cable(PartInfo part, float thickness, Color color, Vector3 start, Vector3 end)
        {
            part.Shapes.Add(new Shape
            {
                Type = PrimitiveType.Cube, Position = start, End = end, Size = V(thickness, thickness, thickness), Color = color, IsCable = true
            });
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
