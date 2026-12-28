using CircuitBound.Core;
using CircuitBound.PCAssembly;
using UnityEngine;

namespace CircuitBound.NetworkSim
{
    public enum SimPartId
    {
        None,
        // The computer room network
        Pc1, Pc2, Pc3, Switch, Router, Internet, Cable1, Cable2, Cable3, RouterCable, InternetCable,
        // Shown only in the Learn tab
        PanBar, LanBar, ManBar, WanBar, BusModel, StarModel, RingModel, MeshModel,
        Octet1, Octet2, Octet3, Octet4, ClassA, ClassB, ClassC, WholeNetwork, FirstHalf, SecondHalf, Ipv6Model,
        // Data that moves between devices
        DataPacket, RequestPacket, ReplyPacket
    }

    public enum LabelSide { None, Above, Below, Left }

    // A device, cable or packet. It is drawn the same way as the parts of the PC Assembly module.
    public class SimPartInfo : PartInfo
    {
        public SimPartId SimId;
        public LabelSide Label;
        public string Caption;          // The name tag on the screen. It can be empty when only a tag is shown.
        public Vector3 RoutePoint;      // Where a packet starts or stops at this device.
    }

    // A second line under a name tag, such as the IP address of a PC.
    public class SimTag
    {
        public SimPartId Part;
        public string Text;
    }

    // One page of the Learn tab.
    public class SimTopic
    {
        public string Title;
        public string Text;
        public string Card = "";                    // The AR card that opens this page. Empty when it has none.
        public SimPartId[] Shown;
        public SimTag[] Tags = new SimTag[0];
        public string Console = "";                 // Text of the Command Prompt. Empty hides it.
        public Vector3[] Path = new Vector3[0];     // A packet travels along these points again and again.
    }

    // One step of a guided activity. A step with Choices waits for the correct answer.
    public class SimStep
    {
        public string Title;
        public string Instruction;
        public string Done;                 // Shown after the step is finished.
        public string Action;               // Text of the orange button. Not used when there are Choices.
        public SimPartId[] Adds = new SimPartId[0];
        public SimPartId Unplugs;           // Hidden only while the result of this step is shown.

        public string[] Choices = new string[0];    // Two or three short answers.
        public int Correct;                         // Position of the correct answer. The first one is 0.
        public string[] WrongNotes;                 // One note per choice. The correct one stays empty.

        public SimTag[] TagsBefore = new SimTag[0];     // Name tag changes when the step opens.
        public SimTag[] TagsAfter = new SimTag[0];      // Name tag changes when the step is finished.
        public string ConsoleBefore = "";
        public string ConsoleAfter = "";

        public SimPartId[] Route = new SimPartId[0];    // The devices a packet passes through.
        public SimPartId Sends;                         // The packet that travels along the route.
        public SimPartId Returns;                       // The packet that comes back, if any.
    }

    public class SimActivity
    {
        public Activity Id;
        public string Card;             // The AR card that opens this activity.
        public SimPartId[] Devices;
        public SimTag[] Tags = new SimTag[0];
        public SimStep[] Steps;
        public string FinishedTitle;
        public string FinishedText;
        public string FinishedAction;
    }

    // All lesson content for the Network Simulation module. Edit the texts here.
    // The network is simulated. The app never touches a real network.
    public static class NetworkSimLibrary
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

        private static readonly SimPartId[] WholeRoom =
        {
            SimPartId.Pc1, SimPartId.Pc2, SimPartId.Pc3, SimPartId.Switch, SimPartId.Router, SimPartId.Internet,
            SimPartId.Cable1, SimPartId.Cable2, SimPartId.Cable3, SimPartId.RouterCable, SimPartId.InternetCable
        };

        // Where the camera looks when the room network is shown.
        public static readonly Vector3 RoomFocus = new Vector3(0.1f, 1.4f, 0f);
        public const float RoomDistance = 13f;

        // ---------- Learn tab ----------

        public static readonly SimTopic[] Topics =
        {
            new SimTopic
            {
                Title = "What is a network?", Card = "Network",
                Text = "A network is a group of devices that are connected so they can share data and resources. The PCs connect to a switch, which passes data inside the room. The router connects the room to other networks, such as the internet.",
                Shown = WholeRoom,
                Path = Points(SimPartId.Pc1, SimPartId.Switch, SimPartId.Router, SimPartId.Internet)
            },
            new SimTopic
            {
                Title = "Network types", Card = "NetworkTypes",
                Text = "<b>PAN:</b> the devices of one person, such as a phone and a headset.\n<b>LAN:</b> one room or building, such as a computer lab.\n<b>MAN:</b> a city.\n<b>WAN:</b> very large areas. The internet is the largest WAN.",
                Shown = new[] { SimPartId.PanBar, SimPartId.LanBar, SimPartId.ManBar, SimPartId.WanBar }
            },
            new SimTopic
            {
                Title = "Bus topology", Card = "BusTopology",
                Text = "A topology is the way devices are arranged. In a bus, all devices share one main cable. It uses little cable and is cheap, but a break in the main cable can stop the whole network. It is rarely used today.",
                Shown = new[] { SimPartId.BusModel },
                Path = new[] { V(-2.4f, 2.4f, 0f), V(-2.4f, 1.4f, 0f), V(2.4f, 1.4f, 0f), V(2.4f, 2.4f, 0f) }
            },
            new SimTopic
            {
                Title = "Star topology", Card = "StarTopology",
                Text = "Every device has its own cable to a switch in the center. If one cable breaks, only that device loses its connection. If the switch fails, everything stops. Most computer labs use a star.",
                Shown = new[] { SimPartId.StarModel },
                Path = new[] { V(-2f, 2.8f, 0f), V(0f, 1.6f, 0f), V(2f, 0.4f, 0f) }
            },
            new SimTopic
            {
                Title = "Ring topology", Card = "RingTopology",
                Text = "Each device connects to the next one until they form a closed loop. Data passes from device to device. In a simple ring, one broken cable or device can stop the whole network.",
                Shown = new[] { SimPartId.RingModel },
                Path = new[] { V(-1.9f, 2.8f, 0f), V(1.9f, 2.8f, 0f), V(1.9f, 0.4f, 0f), V(-1.9f, 0.4f, 0f), V(-1.9f, 2.8f, 0f) }
            },
            new SimTopic
            {
                Title = "Mesh topology", Card = "MeshTopology",
                Text = "In a full mesh, every device connects to every other device. If one cable breaks, data can take another path. It is very reliable, but it needs many cables and costs more. Four devices need 6 cables, and ten devices need 45.",
                Shown = new[] { SimPartId.MeshModel },
                Path = new[] { V(-1.9f, 2.8f, 0f), V(1.9f, 0.4f, 0f), V(1.9f, 2.8f, 0f), V(-1.9f, 0.4f, 0f), V(-1.9f, 2.8f, 0f) }
            },
            new SimTopic
            {
                Title = "IPv4 address", Card = "IpAddress",
                Text = "An IP address identifies a device on a network. An IPv4 address has 32 bits, written as four numbers from 0 to 255. One part names the network, and the other part names the device, called the host. Here, blue is the network and green is the host.",
                Shown = Octets, Tags = OctetTags("192", "168", "1", "10")
            },
            new SimTopic
            {
                Title = "Subnet mask",
                Text = "The subnet mask shows which part of the address is the network. 255 means network, and 0 means host. With 255.255.255.0, also written as /24, PCs in the same local network share the first three numbers. Each PC needs a different last number.",
                Shown = Octets, Tags = OctetTags("255", "255", "255", "0")
            },
            new SimTopic
            {
                Title = "Address classes", Card = "AddressClasses",
                Text = "The first number shows the class.\n<b>A:</b> 1 to 126, for very large networks.\n<b>B:</b> 128 to 191, for medium networks.\n<b>C:</b> 192 to 223, for small networks.\nD is for multicast and E is for research. 127 is for testing your own PC.",
                Shown = new[] { SimPartId.ClassA, SimPartId.ClassB, SimPartId.ClassC }
            },
            new SimTopic
            {
                Title = "Private and public addresses",
                Text = "Private addresses are used only inside local networks:\n10.0.0.0 to 10.255.255.255\n172.16.0.0 to 172.31.255.255\n192.168.0.0 to 192.168.255.255\nA public address is unique on the internet. The router lets the whole room share one, using NAT.",
                Shown = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet, SimPartId.Cable2, SimPartId.RouterCable, SimPartId.InternetCable },
                Tags = new[] { Tag(SimPartId.Pc2, "Private: 192.168.1.10"), Tag(SimPartId.Router, "Public: 203.0.113.5") }
            },
            new SimTopic
            {
                Title = "Default gateway",
                Text = "The default gateway is the address of the router. When a PC sends data to a device outside its own network, it gives the data to the gateway. Without the correct gateway, a PC can reach the PCs in its room but not the internet.",
                Shown = WholeRoom,
                Tags = new[] { Tag(SimPartId.Router, "192.168.1.1") },
                Path = Points(SimPartId.Pc3, SimPartId.Switch, SimPartId.Router, SimPartId.Internet)
            },
            new SimTopic
            {
                Title = "Static and dynamic addresses",
                Text = "<b>Static:</b> a person types the address, and it stays the same. Use it for servers, printers, and routers.\n<b>Dynamic:</b> the network gives the address automatically, and it can change. Use it for student PCs and phones.",
                Shown = new[] { SimPartId.Pc1, SimPartId.Pc3, SimPartId.Switch, SimPartId.Cable1, SimPartId.Cable3 },
                Tags = new[] { Tag(SimPartId.Pc1, "Static"), Tag(SimPartId.Pc3, "Dynamic") }
            },
            new SimTopic
            {
                Title = "DHCP",
                Text = "DHCP gives each device an IP address, subnet mask, gateway, and DNS server automatically. It has four messages: Discover, Offer, Request, and Acknowledge. In a small network, the router usually does this job.",
                Shown = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Cable2, SimPartId.RouterCable },
                Tags = new[] { Tag(SimPartId.Router, "DHCP server") },
                Path = Points(SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Switch, SimPartId.Pc2)
            },
            new SimTopic
            {
                Title = "DNS",
                Text = "People remember names, but devices need IP addresses. DNS finds the IP address of a name such as www.example.com. If DNS fails, you can still reach a device by its IP address, but not by its name.",
                Shown = WholeRoom,
                Tags = new[] { Tag(SimPartId.Internet, "DNS server") },
                Path = Points(SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet, SimPartId.Router, SimPartId.Switch, SimPartId.Pc2)
            },
            new SimTopic
            {
                Title = "Subnetting", Card = "Subnetting",
                Text = "Subnetting divides one network into smaller ones. A /24 network has 256 addresses. A /25 splits it into two networks with 128 addresses each. The first address names the network and the last one is for broadcast, so 126 are left for devices.",
                Shown = new[] { SimPartId.WholeNetwork, SimPartId.FirstHalf, SimPartId.SecondHalf }
            },
            new SimTopic
            {
                Title = "Network commands",
                Text = "<b>ipconfig</b> shows the IP settings of your PC.\n<b>ping</b> tests if another device answers.\n<b>tracert</b> lists the routers on the way to a device.\n<b>nslookup</b> asks DNS for the address of a name.",
                Shown = new[] { SimPartId.Pc2 },
                Console = "C:\\> ping 192.168.1.1\nReply from 192.168.1.1: bytes=32 time<1ms TTL=64\nReply from 192.168.1.1: bytes=32 time<1ms TTL=64"
            },
            new SimTopic
            {
                Title = "How to troubleshoot",
                Text = "Start with the simple things and test one part at a time:\n1. Check the cable and the lights.\n2. Check the settings with ipconfig.\n3. Ping the gateway.\n4. Ping an address on the internet.\n5. Test a name with nslookup.",
                Shown = WholeRoom
            },
            new SimTopic
            {
                Title = "IPv6 introduction", Card = "Ipv6",
                Text = "There are not enough IPv4 addresses for all devices, so IPv6 was made. An IPv6 address has 128 bits, written as eight groups of hexadecimal digits. One set of zero groups can be shortened to two colons, as in 2001:db8:0:1::10.",
                Shown = new[] { SimPartId.Ipv6Model }
            }
        };

        // ---------- Build activity ----------

        public static readonly SimActivity BuildNetwork = new SimActivity
        {
            Id = Activity.BuildNetwork, Card = "BuildNetwork",
            Devices = new[] { SimPartId.Pc1, SimPartId.Pc2, SimPartId.Pc3, SimPartId.Switch },
            FinishedTitle = "Your network works",
            FinishedText = "You built a star network, gave out addresses, tested it, and planned two subnets. Next, solve problems that users report.",
            FinishedAction = "Start troubleshooting",
            Steps = new[]
            {
                new SimStep
                {
                    Title = "Choose a topology",
                    Instruction = "You are setting up a small computer room. If one cable breaks, the other PCs must keep working, and the budget is small. Which topology fits?",
                    Choices = new[] { "Bus", "Star", "Full mesh" }, Correct = 1,
                    WrongNotes = new[] { "A break in the main cable can stop every PC.", "", "It is reliable, but it needs too many cables for a small budget." },
                    Done = "In a star, each PC has its own cable to the switch. One broken cable affects only one PC."
                },
                new SimStep
                {
                    Title = "Connect the PCs",
                    Instruction = "Plug one end of each Ethernet cable into a PC and the other end into the switch.",
                    Action = "Connect", Adds = new[] { SimPartId.Cable1, SimPartId.Cable2, SimPartId.Cable3 },
                    Done = "The PCs are connected in a star. On a real switch, check that the light of each used port is on."
                },
                new SimStep
                {
                    Title = "Connect to the internet",
                    Instruction = "The PCs can only talk to each other for now. Which device connects this room to other networks?",
                    Choices = new[] { "Another switch", "A router", "A longer cable" }, Correct = 1,
                    WrongNotes = new[] { "A switch adds more ports to the same network. It does not connect different networks.", "", "A cable alone cannot join two different networks." },
                    Adds = new[] { SimPartId.Router, SimPartId.RouterCable, SimPartId.Internet, SimPartId.InternetCable },
                    Done = "The router joins the room's network and the internet. It will be the default gateway of the PCs."
                },
                new SimStep
                {
                    Title = "Set the router's address",
                    Instruction = "Inside the room, the router needs a private address. Which one is private?",
                    Choices = new[] { "8.8.8.8", "172.50.1.1", "192.168.1.1" }, Correct = 2,
                    WrongNotes = new[] { "8.8.8.8 is a public address. Google uses it for DNS.", "Private addresses that start with 172 go only from 172.16 to 172.31.", "" },
                    TagsAfter = new[] { Tag(SimPartId.Router, "192.168.1.1") },
                    Done = "The router is 192.168.1.1 with the mask 255.255.255.0. The devices in this room will use addresses that start with 192.168.1."
                },
                new SimStep
                {
                    Title = "Give PC1 a static address",
                    Instruction = "PC1 shares a printer, so its address must not change. The mask is 255.255.255.0. Which address can you type?",
                    Choices = new[] { "192.168.1.1", "192.168.1.10", "192.168.2.10" }, Correct = 1,
                    WrongNotes = new[] { "The router already uses this address. Two devices cannot have the same one.", "", "This belongs to another network, 192.168.2.0." },
                    TagsAfter = new[] { Tag(SimPartId.Pc1, "192.168.1.10") },
                    Done = "PC1 is now 192.168.1.10. It is in the same network as the router, and no other device uses it."
                },
                new SimStep
                {
                    Title = "Turn on DHCP",
                    Instruction = "Typing an address on every PC is slow. Let the router give addresses from 192.168.1.100 to 192.168.1.199. Watch PC2 ask for one.",
                    Action = "Turn on DHCP",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    TagsAfter = new[] { Tag(SimPartId.Pc2, "192.168.1.101"), Tag(SimPartId.Pc3, "192.168.1.102") },
                    Done = "PC2 got 192.168.1.101. PC3 did the same and got 192.168.1.102. The address of PC1 is outside the DHCP range, so it will not be given to another PC."
                },
                new SimStep
                {
                    Title = "Check the settings",
                    Instruction = "Always check the result. On PC2, open the Command Prompt and run ipconfig.",
                    Action = "Run ipconfig",
                    ConsoleBefore = "C:\\> ipconfig",
                    ConsoleAfter = "C:\\> ipconfig\n   IPv4 Address. . . . . . : 192.168.1.101\n   Subnet Mask . . . . . . : 255.255.255.0\n   Default Gateway . . . . : 192.168.1.1",
                    Done = "PC2 has an address in the correct network, the correct mask, and the router as its gateway."
                },
                new SimStep
                {
                    Title = "Send data to PC1",
                    Instruction = "PC2 will ping PC1. Both are in the 192.168.1.0 network. Which way will the data go?",
                    Choices = new[] { "Through the switch", "Through the router", "Through the internet" }, Correct = 0,
                    WrongNotes = new[] { "", "The router is needed only for other networks.", "Data for the same room does not leave the room." },
                    ConsoleBefore = "C:\\> ping 192.168.1.10",
                    ConsoleAfter = "C:\\> ping 192.168.1.10\nReply from 192.168.1.10: bytes=32 time<1ms TTL=128\nPackets: Sent = 4, Received = 4, Lost = 0 (0% loss)",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Pc1 },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "PC1 replied to all four packets. The connection inside the room works."
                },
                new SimStep
                {
                    Title = "Find a website",
                    Instruction = "PC2 wants to open www.example.com, but it needs the IP address of that name first. Which service finds it?",
                    Choices = new[] { "DHCP", "DNS", "NAT" }, Correct = 1,
                    WrongNotes = new[] { "DHCP gives an address to your own PC.", "", "NAT lets many PCs share one public address." },
                    ConsoleBefore = "C:\\> nslookup www.example.com",
                    ConsoleAfter = "C:\\> nslookup www.example.com\nName:    www.example.com\nAddress: 203.0.113.10",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "DNS answered with 203.0.113.10, a sample address for this lesson. PC2 can now contact the website."
                },
                new SimStep
                {
                    Title = "Open the website",
                    Instruction = "The website is in another network. Send the request and watch its path through the default gateway.",
                    Action = "Open website",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "It works. PC2 sent the request to its gateway, the router passed it to the internet, and the reply came back the same way."
                },
                new SimStep
                {
                    Title = "Test the star topology",
                    Instruction = "Unplug the cable of PC3. Which PCs will lose their connection?",
                    Choices = new[] { "All the PCs", "Only PC3", "PC2 and PC3" }, Correct = 1,
                    WrongNotes = new[] { "That can happen in a bus. In a star, each PC has its own cable.", "", "PC2 has its own cable to the switch." },
                    Unplugs = SimPartId.Cable3,
                    Done = "Only PC3 is disconnected. PC1 and PC2 still work. This is why a star is easy to repair. Now plug the cable back in."
                },
                new SimStep
                {
                    Title = "Plan two subnets",
                    Instruction = "The school wants to split 192.168.1.0/24 into two equal networks, one for students and one for staff. Which mask should you use?",
                    Choices = new[] { "/24\n255.255.255.0", "/25\n255.255.255.128", "/26\n255.255.255.192" }, Correct = 1,
                    WrongNotes = new[] { "/24 is the mask you have now. It is still one network.", "", "/26 makes four networks, not two." },
                    Done = "One more network bit makes two networks: 192.168.1.0/25 and 192.168.1.128/25. Each one has 126 addresses for devices."
                },
                new SimStep
                {
                    Title = "Find the subnet",
                    Instruction = "In your /25 plan, a new PC gets the address 192.168.1.130. Which subnet does it belong to?",
                    Choices = new[] { "192.168.1.0/25", "192.168.1.128/25" }, Correct = 1,
                    WrongNotes = new[] { "The first subnet ends at 192.168.1.127.", "" },
                    Done = "The second subnet goes from 128 to 255, so 130 is inside it. A PC in the first subnet needs a router to reach it."
                }
            }
        };

        // ---------- Troubleshooting activity ----------

        public static readonly SimActivity Troubleshoot = new SimActivity
        {
            Id = Activity.Troubleshoot, Card = "Troubleshoot",
            Devices = new[]
            {
                SimPartId.Pc1, SimPartId.Pc2, SimPartId.Pc3, SimPartId.Switch, SimPartId.Router, SimPartId.Internet,
                SimPartId.Cable2, SimPartId.Cable3, SimPartId.RouterCable, SimPartId.InternetCable
            },
            Tags = new[]
            {
                Tag(SimPartId.Pc1, "192.168.1.10"), Tag(SimPartId.Pc2, "192.168.1.101"), Tag(SimPartId.Pc3, "192.168.1.102"),
                Tag(SimPartId.Router, "192.168.1.1")
            },
            FinishedTitle = "All problems are solved",
            FinishedText = "You fixed a cable, DHCP, a wrong gateway, a wrong network, an address conflict, and DNS. Next, test yourself with the quiz.",
            FinishedAction = "Take the quiz",
            Steps = new[]
            {
                new SimStep
                {
                    Title = "Report 1: PC1 is offline",
                    Instruction = "PC1 cannot reach anything, but the other PCs work. Look at the network. What should you check first?",
                    Choices = new[] { "The router", "PC1's cable", "The website" }, Correct = 1,
                    WrongNotes = new[] { "The other PCs use the same router and they work.", "", "PC1 cannot reach the PCs in its own room either." },
                    TagsBefore = new[] { Tag(SimPartId.Pc1, "No connection") },
                    TagsAfter = new[] { Tag(SimPartId.Pc1, "192.168.1.10") },
                    ConsoleBefore = "C:\\> ping 192.168.1.1\nPING: transmit failed. General failure.",
                    Adds = new[] { SimPartId.Cable1 },
                    Done = "The cable was unplugged, and you connected it again. When only one PC has a problem, start with that PC."
                },
                new SimStep
                {
                    Title = "Test the repair",
                    Instruction = "Do not guess that it works. Ping the router from PC1.",
                    Action = "Run ping",
                    ConsoleBefore = "C:\\> ping 192.168.1.1",
                    ConsoleAfter = "C:\\> ping 192.168.1.1\nReply from 192.168.1.1: bytes=32 time<1ms TTL=64\nPackets: Sent = 4, Received = 4, Lost = 0 (0% loss)",
                    Route = new[] { SimPartId.Pc1, SimPartId.Switch, SimPartId.Router },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "The router replied, so PC1 is connected again. Report 1 is solved."
                },
                new SimStep
                {
                    Title = "Report 2: a strange address",
                    Instruction = "PC2 has no internet, and its cable is fine. You run ipconfig. What does an address that starts with 169.254 mean?",
                    Choices = new[] { "DHCP did not answer", "DNS is wrong", "The PC has a virus" }, Correct = 0,
                    WrongNotes = new[] { "", "A DNS problem does not change the address of the PC.", "Windows itself chose this address. It is not a sign of a virus." },
                    TagsBefore = new[] { Tag(SimPartId.Pc2, "169.254.23.7") },
                    ConsoleBefore = "C:\\> ipconfig\n   IPv4 Address. . . . . . : 169.254.23.7\n   Subnet Mask . . . . . . : 255.255.0.0\n   Default Gateway . . . . :",
                    ConsoleAfter = "C:\\> ipconfig\n   IPv4 Address. . . . . . : 169.254.23.7\n   Subnet Mask . . . . . . : 255.255.0.0\n   Default Gateway . . . . :",
                    Done = "Windows gives itself a 169.254 address when no DHCP server answers. You find that DHCP was turned off on the router, and you turn it on again."
                },
                new SimStep
                {
                    Title = "Get a new address",
                    Instruction = "DHCP is on again, but PC2 still has the old address. Which command asks DHCP for a new one?",
                    Choices = new[] { "ipconfig /all", "ipconfig /renew", "nslookup" }, Correct = 1,
                    WrongNotes = new[] { "This shows more details, but it changes nothing.", "", "This asks DNS about a name." },
                    ConsoleAfter = "C:\\> ipconfig /renew\n   IPv4 Address. . . . . . : 192.168.1.101\n   Subnet Mask . . . . . . : 255.255.255.0\n   Default Gateway . . . . : 192.168.1.1",
                    TagsAfter = new[] { Tag(SimPartId.Pc2, "192.168.1.101") },
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "PC2 has a correct address again. Report 2 is solved."
                },
                new SimStep
                {
                    Title = "Report 3: no internet on PC3",
                    Instruction = "PC3 can ping PC1, but it cannot reach the internet. Someone typed its settings by hand. Which setting is wrong?",
                    Choices = new[] { "IP address", "Subnet mask", "Default gateway" }, Correct = 2,
                    WrongNotes = new[] { "The address is in the correct network, so PC3 can reach PC1.", "The mask is the same on every PC in this room.", "" },
                    TagsBefore = new[] { Tag(SimPartId.Pc3, "192.168.1.30") },
                    ConsoleBefore = "C:\\> ipconfig\n   IPv4 Address. . . . . . : 192.168.1.30\n   Subnet Mask . . . . . . : 255.255.255.0\n   Default Gateway . . . . : 192.168.1.254",
                    ConsoleAfter = "C:\\> ipconfig\n   IPv4 Address. . . . . . : 192.168.1.30\n   Subnet Mask . . . . . . : 255.255.255.0\n   Default Gateway . . . . : 192.168.1.1",
                    Done = "The router is 192.168.1.1, not 192.168.1.254. You corrected the default gateway."
                },
                new SimStep
                {
                    Title = "Test outside the room",
                    Instruction = "Ping 8.8.8.8 from PC3. It is a public address, so the data must pass through the gateway.",
                    Action = "Run ping",
                    ConsoleBefore = "C:\\> ping 8.8.8.8",
                    ConsoleAfter = "C:\\> ping 8.8.8.8\nReply from 8.8.8.8: bytes=32 time=24ms TTL=117\nPackets: Sent = 4, Received = 4, Lost = 0 (0% loss)",
                    Route = new[] { SimPartId.Pc3, SimPartId.Switch, SimPartId.Router, SimPartId.Internet },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "PC3 can reach the internet. Report 3 is solved."
                },
                new SimStep
                {
                    Title = "Report 4: PC1 cannot find PC3",
                    Instruction = "The address of PC3 was changed again. Now PC1 cannot ping it. The mask is 255.255.255.0. Why?",
                    Choices = new[] { "Different networks", "The switch is full", "Too much distance" }, Correct = 0,
                    WrongNotes = new[] { "", "The switch still has free ports, and PC3 was working before.", "The PCs are in the same room, and the cables did not change." },
                    TagsBefore = new[] { Tag(SimPartId.Pc3, "192.168.2.30") },
                    ConsoleBefore = "C:\\> ping 192.168.2.30\nRequest timed out.\nPackets: Sent = 4, Received = 0, Lost = 4 (100% loss)",
                    TagsAfter = new[] { Tag(SimPartId.Pc3, "192.168.1.30") },
                    Done = "With this mask, 192.168.1 and 192.168.2 are different networks. You changed PC3 back to 192.168.1.30, and the ping works."
                },
                new SimStep
                {
                    Title = "Report 5: address conflict",
                    Instruction = "Windows on PC3 says that another computer has the same IP address. Look at the addresses. What is the best fix?",
                    Choices = new[] { "Turn off the switch", "Change the mask", "Use a free address" }, Correct = 2,
                    WrongNotes = new[] { "That disconnects every PC, and the conflict comes back.", "The two PCs would still have the same address.", "" },
                    TagsBefore = new[] { Tag(SimPartId.Pc3, "192.168.1.10") },
                    TagsAfter = new[] { Tag(SimPartId.Pc3, "192.168.1.102") },
                    Done = "PC1 already uses 192.168.1.10. You set PC3 to get its address from DHCP, and it received 192.168.1.102."
                },
                new SimStep
                {
                    Title = "Report 6: websites do not open",
                    Instruction = "No PC can open a website by its name, but a ping to 8.8.8.8 works. Which service has the problem?",
                    Choices = new[] { "DHCP", "DNS", "File sharing" }, Correct = 1,
                    WrongNotes = new[] { "The PCs have correct addresses, so DHCP did its job.", "", "File sharing is not used to open websites." },
                    ConsoleBefore = "C:\\> ping www.example.com\nPing request could not find host www.example.com.",
                    ConsoleAfter = "C:\\> nslookup www.example.com\nName:    www.example.com\nAddress: 203.0.113.10",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "The router had a wrong DNS server address. You corrected it, and nslookup now finds the address of the name."
                },
                new SimStep
                {
                    Title = "Check the full path",
                    Instruction = "Finish with one last test. Run tracert on PC2 to list the routers between it and a public address.",
                    Action = "Run tracert",
                    ConsoleBefore = "C:\\> tracert 8.8.8.8",
                    ConsoleAfter = "C:\\> tracert 8.8.8.8\n  1    <1 ms    <1 ms    <1 ms  192.168.1.1\n  2     9 ms     8 ms     9 ms  203.0.113.1\n  3    24 ms    23 ms    24 ms  8.8.8.8",
                    Route = new[] { SimPartId.Pc2, SimPartId.Switch, SimPartId.Router, SimPartId.Internet },
                    Sends = SimPartId.RequestPacket, Returns = SimPartId.ReplyPacket,
                    Done = "The first line is your own router. The switch is not listed because tracert shows only routers and the destination. A real path usually has more lines."
                }
            }
        };

        // ---------- 3D models ----------
        // The network stands upright like a diagram: PCs at the bottom, then the switch, then the router.
        // Negative Z is toward the student.

        // This is a method because the topics above also need the positions, before any part is built.
        private static Vector3 RoutePointOf(SimPartId id)
        {
            switch (id)
            {
                case SimPartId.Pc1: return V(-2.9f, 1.75f, 0.1f);
                case SimPartId.Pc2: return V(0f, 1.75f, 0.1f);
                case SimPartId.Pc3: return V(2.9f, 1.75f, 0.1f);
                case SimPartId.Switch: return V(0f, 2.75f, -0.1f);
                case SimPartId.Router: return V(0f, 4.15f, -0.1f);
                case SimPartId.Internet: return V(2.9f, 4.15f, -0.1f);
                default: return Vector3.zero;
            }
        }

        public static SimPartInfo[] CreateParts()
        {
            return new[]
            {
                BuildPc(SimPartId.Pc1, "PC1", -2.9f, Blue),
                BuildPc(SimPartId.Pc2, "PC2", 0f, Green),
                BuildPc(SimPartId.Pc3, "PC3", 2.9f, Orange),
                BuildSwitch(),
                BuildRouter(),
                BuildInternet(),
                BuildCable(SimPartId.Cable1, "Cable of PC1", V(-2.9f, 1.5f, 0.3f), V(-0.55f, 2.6f, 0.3f)),
                BuildCable(SimPartId.Cable2, "Cable of PC2", V(0f, 1.5f, 0.3f), V(0f, 2.6f, 0.3f)),
                BuildCable(SimPartId.Cable3, "Cable of PC3", V(2.9f, 1.5f, 0.3f), V(0.55f, 2.6f, 0.3f)),
                BuildCable(SimPartId.RouterCable, "Cable to the router", V(0f, 2.8f, 0.3f), V(0f, 4f, 0.3f)),
                BuildCable(SimPartId.InternetCable, "Internet line", V(0.8f, 4.15f, 0.3f), V(2.3f, 4.15f, 0.3f)),

                BuildRangeBar(SimPartId.PanBar, "PAN", "a person", -2.7f, 0.4f, Green),
                BuildRangeBar(SimPartId.LanBar, "LAN", "a building", -0.9f, 1f, Blue),
                BuildRangeBar(SimPartId.ManBar, "MAN", "a city", 0.9f, 1.8f, Orange),
                BuildRangeBar(SimPartId.WanBar, "WAN", "the world", 2.7f, 2.8f, Red),
                BuildBus(), BuildStar(), BuildRing(), BuildMesh(),

                BuildOctet(SimPartId.Octet1, "First number", -2.25f, Blue),
                BuildOctet(SimPartId.Octet2, "Second number", -0.75f, Blue),
                BuildOctet(SimPartId.Octet3, "Third number", 0.75f, Blue),
                BuildOctet(SimPartId.Octet4, "Fourth number", 2.25f, Green),
                BuildClass(SimPartId.ClassA, "Class A: 1 to 126", 3.6f, 1),
                BuildClass(SimPartId.ClassB, "Class B: 128 to 191", 2.1f, 2),
                BuildClass(SimPartId.ClassC, "Class C: 192 to 223", 0.6f, 3),
                BuildBlock(SimPartId.WholeNetwork, "192.168.1.0/24", 0f, 2.4f, 6f, Blue),
                BuildBlock(SimPartId.FirstHalf, "192.168.1.0/25", -1.55f, 0.6f, 2.9f, Green),
                BuildBlock(SimPartId.SecondHalf, "192.168.1.128/25", 1.55f, 0.6f, 2.9f, Orange),
                BuildIpv6(),

                BuildPacket(SimPartId.DataPacket, "Data", Yellow),
                BuildPacket(SimPartId.RequestPacket, "Request", Yellow),
                BuildPacket(SimPartId.ReplyPacket, "Reply", Green)
            };
        }

        private static SimPartInfo BuildPc(SimPartId id, string name, float x, Color screen)
        {
            SimPartInfo p = NewPart(id, name, name, LabelSide.Below);
            // System unit
            Box(p, x - 0.8f, 0.7f, 0.1f, 0.5f, 1.4f, 1.1f, DarkSteel);
            Box(p, x - 0.8f, 1.15f, -0.46f, 0.36f, 0.1f, 0.03f, Black);
            Box(p, x - 0.8f, 0.92f, -0.46f, 0.1f, 0.1f, 0.03f, screen);
            // Monitor
            Box(p, x + 0.25f, 1.05f, 0.2f, 1.5f, 0.95f, 0.1f, Black);
            Box(p, x + 0.25f, 1.05f, 0.14f, 1.36f, 0.81f, 0.03f, screen);
            Box(p, x + 0.25f, 0.32f, 0.25f, 0.15f, 0.54f, 0.08f, Steel);
            Box(p, x + 0.25f, 0.03f, 0.2f, 0.7f, 0.06f, 0.45f, Steel);
            // Keyboard
            Box(p, x + 0.25f, 0.04f, -0.4f, 1.15f, 0.07f, 0.36f, Black);
            Box(p, x + 0.25f, 0.09f, -0.4f, 1.05f, 0.04f, 0.27f, Silver);
            return p;
        }

        private static SimPartInfo BuildSwitch()
        {
            SimPartInfo p = NewPart(SimPartId.Switch, "Switch", "Switch", LabelSide.Left);
            Box(p, 0f, 2.75f, 0.35f, 1.7f, 0.34f, 0.7f, DarkSteel);
            Box(p, 0f, 2.75f, -0.01f, 1.6f, 0.26f, 0.03f, Steel);
            for (int port = 0; port < 6; port++)
            {
                float x = -0.62f + port * 0.25f;
                Box(p, x, 2.71f, -0.03f, 0.16f, 0.13f, 0.03f, Black);
                Box(p, x, 2.83f, -0.03f, 0.06f, 0.04f, 0.03f, Green);
            }
            return p;
        }

        private static SimPartInfo BuildRouter()
        {
            SimPartInfo p = NewPart(SimPartId.Router, "Router", "Router", LabelSide.Left);
            Box(p, 0f, 4.15f, 0.35f, 1.6f, 0.32f, 0.8f, White);
            Box(p, 0f, 4.15f, -0.06f, 1.5f, 0.2f, 0.03f, DarkSteel);
            for (int item = 0; item < 4; item++)
            {
                Box(p, -0.5f + item * 0.18f, 4.15f, -0.08f, 0.07f, 0.06f, 0.03f, Green);
            }
            Cylinder(p, -0.65f, 4.7f, 0.65f, 0.09f, 0.9f, Vector3.zero, Black);
            Cylinder(p, 0.65f, 4.7f, 0.65f, 0.09f, 0.9f, Vector3.zero, Black);
            return p;
        }

        // The internet is drawn as a cloud, as in most network diagrams.
        private static SimPartInfo BuildInternet()
        {
            SimPartInfo p = NewPart(SimPartId.Internet, "Internet", "Internet", LabelSide.Below);
            Vector3 front = new Vector3(90f, 0f, 0f);
            Box(p, 2.9f, 4f, 0.35f, 1.3f, 0.5f, 0.4f, White);
            Cylinder(p, 2.3f, 4.05f, 0.35f, 0.6f, 0.4f, front, White);
            Cylinder(p, 3.5f, 4.05f, 0.35f, 0.6f, 0.4f, front, White);
            Cylinder(p, 2.7f, 4.35f, 0.35f, 0.75f, 0.42f, front, White);
            Cylinder(p, 3.15f, 4.4f, 0.35f, 0.65f, 0.38f, front, White);
            return p;
        }

        private static SimPartInfo BuildCable(SimPartId id, string name, Vector3 start, Vector3 end)
        {
            SimPartInfo p = NewPart(id, name, "", LabelSide.None);
            Cable(p, 0.09f, Blue, start, end);
            return p;
        }

        private static SimPartInfo BuildRangeBar(SimPartId id, string name, string range, float x, float height, Color color)
        {
            SimPartInfo p = NewPart(id, name, name + "\n" + range, LabelSide.Below);
            Box(p, x, height / 2f, 0f, 1.1f, height, 0.8f, color);
            return p;
        }

        private static SimPartInfo BuildBus()
        {
            SimPartInfo p = NewPart(SimPartId.BusModel, "Bus topology", "", LabelSide.None);
            Cable(p, 0.14f, Orange, V(-3.2f, 1.4f, 0.2f), V(3.2f, 1.4f, 0.2f));
            // The ends of the main cable have terminators.
            Box(p, -3.3f, 1.4f, 0.2f, 0.2f, 0.36f, 0.36f, Red);
            Box(p, 3.3f, 1.4f, 0.2f, 0.2f, 0.36f, 0.36f, Red);
            Vector3[] nodes = { V(-2.4f, 2.4f, 0f), V(-0.8f, 0.4f, 0f), V(0.8f, 2.4f, 0f), V(2.4f, 2.4f, 0f), V(2.4f, 0.4f, 0f) };
            foreach (Vector3 node in nodes)
            {
                Link(p, node, V(node.x, 1.4f, 0f));
                Node(p, node);
            }
            return p;
        }

        private static SimPartInfo BuildStar()
        {
            SimPartInfo p = NewPart(SimPartId.StarModel, "Star topology", "", LabelSide.None);
            Vector3 center = V(0f, 1.6f, 0f);
            Vector3[] nodes = { V(-2f, 2.8f, 0f), V(2f, 2.8f, 0f), V(2f, 0.4f, 0f), V(-2f, 0.4f, 0f) };
            foreach (Vector3 node in nodes)
            {
                Link(p, node, center);
                Node(p, node);
            }
            Box(p, 0f, 1.6f, 0.1f, 1.1f, 0.4f, 0.5f, DarkSteel);
            for (int port = 0; port < 4; port++) Box(p, -0.36f + port * 0.24f, 1.6f, -0.17f, 0.14f, 0.14f, 0.04f, Green);
            return p;
        }

        private static SimPartInfo BuildRing()
        {
            SimPartInfo p = NewPart(SimPartId.RingModel, "Ring topology", "", LabelSide.None);
            for (int i = 0; i < Corners.Length; i++)
            {
                Link(p, Corners[i], Corners[(i + 1) % Corners.Length]);
                Node(p, Corners[i]);
            }
            return p;
        }

        private static SimPartInfo BuildMesh()
        {
            SimPartInfo p = NewPart(SimPartId.MeshModel, "Mesh topology", "", LabelSide.None);
            for (int i = 0; i < Corners.Length; i++)
            {
                for (int other = i + 1; other < Corners.Length; other++) Link(p, Corners[i], Corners[other]);
                Node(p, Corners[i]);
            }
            return p;
        }

        private static SimPartInfo BuildOctet(SimPartId id, string name, float x, Color color)
        {
            SimPartInfo p = NewPart(id, name, "", LabelSide.Below);
            Box(p, x, 0.6f, 0f, 1.25f, 1.2f, 0.6f, color);
            // Eight small marks: one number holds eight bits.
            for (int bit = 0; bit < 8; bit++) Box(p, x - 0.455f + bit * 0.13f, 0.6f, -0.31f, 0.08f, 0.5f, 0.03f, White);
            return p;
        }

        // Four blocks: blue for the network part, green for the host part.
        private static SimPartInfo BuildClass(SimPartId id, string name, float y, int networkBlocks)
        {
            SimPartInfo p = NewPart(id, name, name, LabelSide.Below);
            for (int block = 0; block < 4; block++)
            {
                Box(p, -1.8f + block * 1.2f, y, 0f, 1.1f, 0.6f, 0.5f, block < networkBlocks ? Blue : Green);
            }
            return p;
        }

        private static SimPartInfo BuildBlock(SimPartId id, string name, float x, float y, float width, Color color)
        {
            SimPartInfo p = NewPart(id, name, name, LabelSide.Below);
            Box(p, x, y, 0f, width, 0.8f, 0.6f, color);
            return p;
        }

        private static SimPartInfo BuildIpv6()
        {
            SimPartInfo p = NewPart(SimPartId.Ipv6Model, "IPv6 address", "8 groups of 16 bits", LabelSide.Below);
            for (int group = 0; group < 8; group++)
            {
                Box(p, -2.8f + group * 0.8f, 0.6f, 0f, 0.7f, 1f, 0.5f, group < 4 ? Blue : Green);
            }
            return p;
        }

        // Packets are built around the center point because they move.
        private static SimPartInfo BuildPacket(SimPartId id, string name, Color color)
        {
            SimPartInfo p = NewPart(id, name, name, LabelSide.Above);
            Box(p, 0f, 0f, 0f, 0.38f, 0.38f, 0.38f, color);
            Box(p, 0f, 0f, 0f, 0.42f, 0.11f, 0.42f, White);
            return p;
        }

        // ---------- Helpers ----------

        private static readonly Vector3[] Corners = { V(-1.9f, 2.8f, 0f), V(1.9f, 2.8f, 0f), V(1.9f, 0.4f, 0f), V(-1.9f, 0.4f, 0f) };

        private static SimPartId[] Octets => new[] { SimPartId.Octet1, SimPartId.Octet2, SimPartId.Octet3, SimPartId.Octet4 };

        private static SimTag Tag(SimPartId part, string text)
        {
            return new SimTag { Part = part, Text = text };
        }

        private static SimTag[] OctetTags(string first, string second, string third, string fourth)
        {
            return new[]
            {
                Tag(SimPartId.Octet1, first), Tag(SimPartId.Octet2, second), Tag(SimPartId.Octet3, third), Tag(SimPartId.Octet4, fourth)
            };
        }

        private static Vector3[] Points(params SimPartId[] devices)
        {
            Vector3[] points = new Vector3[devices.Length];
            for (int i = 0; i < devices.Length; i++) points[i] = RoutePointOf(devices[i]);
            return points;
        }

        private static SimPartInfo NewPart(SimPartId id, string name, string caption, LabelSide label)
        {
            // New parts drop into place from above.
            return new SimPartInfo
            {
                SimId = id, Name = name, Caption = caption, Label = label,
                RoutePoint = RoutePointOf(id), StartOffset = new Vector3(0f, 1.5f, 0f)
            };
        }

        // A small computer for the topology models.
        private static void Node(PartInfo part, Vector3 center)
        {
            Box(part, center.x, center.y + 0.08f, 0f, 0.95f, 0.65f, 0.12f, Black);
            Box(part, center.x, center.y + 0.08f, -0.07f, 0.83f, 0.53f, 0.03f, Blue);
            Box(part, center.x, center.y - 0.33f, 0f, 0.12f, 0.2f, 0.1f, Steel);
            Box(part, center.x, center.y - 0.44f, 0f, 0.5f, 0.06f, 0.35f, Steel);
        }

        private static void Link(PartInfo part, Vector3 start, Vector3 end)
        {
            // Behind the computers, so the screens stay visible.
            Vector3 behind = V(0f, 0f, 0.2f);
            Cable(part, 0.08f, Silver, start + behind, end + behind);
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
