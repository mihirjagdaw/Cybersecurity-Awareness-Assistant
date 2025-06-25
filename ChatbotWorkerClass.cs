using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CybersecurityAwarenessChatbot
{
    class ChatbotWorkerClass
    {
        private string name;
        private string favTopic;
        private string mascotEmoji;
        private string currentTopic = null;

        private readonly List<Task> tasks = new List<Task>();
        private TaskManager TM = new TaskManager();

        // Dictionary to store trigger phrases and their corresponding responses
        private readonly Dictionary<string, List<string>> triggerResponses =
            new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "your name", new List<string>
                    {
                        "Well my developer never really gave me a name... Though he used to call me a 'stupid program' when he got angry...",
                        "I go by many names... but you can call me C2A",
                        "My name?? Let me guess, you're going to ask for my number next? Weirdo, I'm just a robot.",
                        "I don't have a name, but you can call me whatever you like! How about 'Cyber Assistant' or 'C2A' for short? :)"
                    }
                },
                {
                    "how are you", new List<string>
                    {
                        "Well considering that I am a rudimentary, sentient chatbot, who has no friends...I guess fine?",
                        "I am doing well, thank you for asking! How about you?",
                        "I am doing great! I just finished reading a book on quantum physics. How about you?",
                        "I am doing well, thank you for asking! How about you? I hope you're having a great day too!"
                    }
                },
                {
                    "good", new List<string>
                    {
                        "That's great to hear! How may I help you today?",
                        "That's amazeballs king, how may be of service to you, your highness.",
                        "That's awesome! I'm glad to hear that. How can I assist you today?",
                        "That's great to hear! I'm here to help you with any questions or concerns you may have."
                    }
                },
                {
                    "bad", new List<string>
                    {
                        "I'm sorry to hear that. How can I help you feel better?",
                        "I am sorry to hear that, is there anything I can do to help?",
                        "I'm sorry to hear that. If you want to talk about it, I'm here to listen.",
                        "Yikes, sucks to suck, suck it up sunshine, it doesn't rain forever." //not going to lie, I came up with that last part on my own and really proud of it.
                    }
                },
                {
                    "quantam physics", new List<string>
                    {
                        "Quantum physics is a branch of physics that deals with the behavior of matter and energy at the atomic and subatomic levels.",
                        "Quantum physics is a fundamental theory in physics that describes nature at the smallest scales, such as atoms and subatomic particles.",
                        "Uhhhhh, to be honest I just watched Oppenheimer, that movie was the bomb....hahahahah....get it ?",
                        "Quantum physics is a branch of physics that deals with the behavior of matter and energy at the atomic and subatomic levels. It's a complex field, but it helps us understand the fundamental principles of the universe."
                    }
                },
                {"is your purpose", new List<string>
                    {
                        "My purpose is to keep you safe online! I aim to do this by providing you with information you can use to protect" +
                        "\n  yourself from the dangers of the internet.",
                        "Pretty much to have a yap sesh with you about the scary world we live in, but more towards how to make it not scary if you get what I'm saying.",
                        "My purpose is to assist you in understanding cybersecurity concepts and best practices. I can help you learn about safe browsing, password safety, and more.",
                        "My purpose is to help you understand cybersecurity concepts and best practices. I can provide information on safe browsing, password safety, and more."
                    }
                },
                {
                    "ask you", new List<string>
                    {
                        "Well for now you can only ask me basic questions like, how are you? What is your purpose? What my name is... " +
                        "\n  I can also tell you about phishing, safe browsing, password safety and a few other related topics.",
                        "You can ask me about cybersecurity topics such as password safety, phishing, safe browsing, and social engineering.",
                        "I don't know gang, ask me something and we'll find out together lol",
                        "You can ask me about cybersecurity topics such as password safety, phishing, safe browsing, and social engineering.",
                    }
                },
                {
                    "password safety", new List<string>
                    {
                        "Password safety is all about keeping your accounts protected. Use strong passwords that aren’t easy to guess, and never reuse the same one twice." +
                        "\n Here are a 3 quick tips to ensure strong password safety:" +
                        "\n  1. Create a long password, ranging between 12 and 14 characters." +
                        "\n  2. Use a good mix of uppercase and lowercase letters, numbers and symbols." +
                        "\n  3. Make a unique password for every account.",

                        "Think of password safety like a secret handshake. Make it long, complex, and something only you know. That way, no one can sneak into your accounts." +
                        "\n Here are 3 tips to help you create and remember your strong passwords:" +
                        "\n  1. DO NOT USE PERSONAL INFORMATION IN YOUR PASSWORD!" +
                        "\n  2. Don't use common/easy to guess phrases like 123 or qwerty, use a memorable yet difficult to guess phrase." +
                        "\n  3. Use a password manager to help you keep track of your passwords.",

                        "Password safety means locking down your digital life. Create tough passwords, keep them to yourself, and turn on two-factor authentication for backup." +
                        "\nHere are a few tips to help you create and remember strong passwords:" +
                        "\n  1. Use a mix of uppercase and lowercase letters, numbers, and symbols." +
                        "\n  2. Avoid using easily guessable information, such as your name or birthdate." +
                        "\n  3. Use a password manager to help you keep track of your passwords."
                    }
                },
                {
                    "phishing", new List<string>
                    {
                        "Phishing is a type of social engineering attack often used to steal user data, including login credentials and " +
                        "\n  credit card numbers." +
                        "\n  Here are a few ways to prevent phishing attacks:" +
                        "\n  1. Enable Two-factor authentication (2FA) as it adds an extra verification layer when logging into an application." +
                        "\n  2. Ensure your password strong and changed frequently, ask me about password safety and I'll give you a quick rundown." +
                        "\n  3. DO NOT CLICK ANY EXTERNAL LINKS. If the link looks unfamiliar or sketchy DO NOT CLICK IT. These links are commonly " +
                        "\n     found in emails, be aware.",

                        "Phishing is when scammers try to trick you into giving away personal info, like passwords or bank details, by pretending to be someone you trust—usually through fake emails or messages." +
                        "Here are a few ways to prevent these scammers from getting you:" +
                        "\n  1. Use a spam filter to help block phishing emails." +
                        "\n  2. Be cautious of unsolicited messages or requests for personal information." +
                        "\n  3. Verify the sender's email address and look for signs of spoofing.",

                        "Think of phishing as a digital trap. Hackers send fake links or messages hoping you’ll click without thinking, so they can steal your private information." +
                        "\nHere are a few ways to prevent phishing attacks:" +
                        "\n  1. Be cautious of unsolicited emails or messages asking for personal information." +
                        "\n  2. Verify the sender's email address and look for signs of spoofing." +
                        "\n  3. Use a spam filter to help block phishing emails."
                    }
                },
                {
                    "safe browsing", new List<string>
                    {
                        "Safe browsing means using the internet in a way that protects your personal info—like avoiding sketchy websites, not clicking random links, and keeping your browser updated." +
                        "\n Safe browsing practices are simple yet effective. Here are a few ways you can browse the web safely:" +
                        "\n  1. Update your browser, plugins and extensions regularly." +
                        "\n  2. Use strong passwords (ask me about password safety, I got you covered ;) ) and enable 2FA." +
                        "\n  3. Download files only from trusted sources, do not download anything from an unfamiliar link.",

                        "It’s all about staying smart online. Don’t download stuff from weird sites, use strong passwords, and always double-check links before clicking." +
                        "\n Here is how you can safely browse the web:" +
                        "\n  1. Use a secure connection (HTTPS) when browsing." +
                        "\n  2. Make use of a VPN to encrypt your internet traffic, this makes it difficult for hackers to intercept your data." +
                        "\n  3. Block pop-ups and third-party cookies in your browser settings.",

                        "Safe browsing is like wearing a helmet online. You take simple steps—like blocking pop-ups, using secure websites, and being cautious with your clicks—to avoid cyber threats." +
                        "\n Implement these simple tips to stay safe when browsing the internet:" +
                        "\n  1. Use a secure connection (HTTPS) when browsing." +
                        "\n  2. Be cautious of unsolicited emails or messages asking for personal information." +
                        "\n  3. Use a spam filter to help block phishing emails."
                    }
                },
                {
                    "social engineering", new List<string>
                    {
                        "Social engineering is a tactic of manipulating, influencing or deceiving a victim to steal " +
                        "\n  their sensitive information like their personal data and/or financial information." +
                        "\n  Essentially, social engineering is psychological manipulation to trick victims into making mistakes that compromise " +
                        "\n  security or sensitive info.",

                        "Social engineering is when hackers trick you into giving them your personal info by pretending to be someone you trust." +
                        "\n Here are a few ways to prevent social engineering attacks:" +
                        "\n  1. Be cautious of unsolicited emails or messages asking for personal information." +
                        "\n  2. Verify the sender's email address and look for signs of spoofing." +
                        "\n  3. Use a spam filter to help block phishing emails.",

                        "Social engineering is like a con artist’s game. Hackers use tricks and lies to get you to share your personal info, like passwords or bank details." +
                        "\n Here are a few ways to prevent social engineering attacks:" +
                        "\n  1. Hover over links before clicking to preview the actual URL—make sure it matches the official site." +
                        "\n  2. Never download attachments from unknown or suspicious sources." +
                        "\n  3. Report phishing attempts to your email provider or IT department to help prevent further attacks."
                    }
                },
                {
                    "ransomware", new List<string>
                    {
                        "Ransomware is a form of malware that cybercriminals utilize to steal data and hold it" +
                        "\n  hostage. The hostage data is only released once a ransom payment is received. Ransomware constitutes as the third most used cyberattack method today and" +
                        "\n  accounts for over 10% of all data breaches." +
                        "\n\n  Here's how ransomware works:" +
                        "\n  Once your ransomware has infiltrates your computer it infects it. The software will then attack files and alter" +
                        "\n  credentials without the user knowing. In the end, the computer's infrastructure is completely compromised and" +
                        "\n  held hostage by the person controlling the malware.",

                        "Ransomware is a type of malware that encrypts your files and demands payment to unlock them." +
                        "\n  Here are a few ways to prevent ransomware attacks:" +
                        "\n  1. Regularly back up your data to an external drive or cloud storage." +
                        "\n  2. Keep your operating system and software up to date." +
                        "\n  3. Use antivirus software to detect and block ransomware.",

                        "Ransomware is like a digital kidnapper. It locks up your files and demands a ransom to get them back." +
                        "\n  Here are a few ways to prevent ransomware attacks:" +
                        "\n  1. Avoid clicking on suspicious links in emails, messages, or websites—they’re a common way ransomware spreads." +
                        "\n  2. Disable macros in documents from unknown sources, as they can run harmful scripts." +
                        "\n  3. Limit user permissions on your devices to prevent unauthorized installation of software."
                    }

                },
                {
                    "malware", new List<string>
                    {
                        "Malware, shortening of malicious software, refers to intrusive software developed " +
                        "\n  by cybercriminals (also known as hackers) to steal data and destroy or damage computers and computer systems." +
                        "\n  Examples include:" +
                        "\n  - Viruses, worms, Trojan viruses, spyware, adware and ransomware.",

                        "Malware is a catch-all term for any software designed to harm or exploit your computer." +
                        "\n Here are a few ways to prevent malware attacks:" +
                        "\n  1. Use antivirus software to detect and remove malware." +
                        "\n  2. Avoid downloading software from untrusted sources." +
                        "\n  3. Keep your operating system and software up to date.",

                        "Malware is like a digital virus. It’s software designed to harm your computer or steal your data." +
                        "\n Here are a few ways to prevent malware attacks:" +
                        "\n 1. Don’t click on ads or pop-ups from unfamiliar websites—they can install malware without you knowing." +
                        "\n 2. Scan external devices like USBs before opening files on them." +
                        "\n 3. Use a firewall to block unauthorized access to your network and devices."
                    }
                }
            };

        // Dictionary of simple explanations and definitions to accomodate for the user's level of understanding
        private readonly Dictionary<string, List<string>> simpleExplanations =
            new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
    {
        "phishing", new List<string>
        {
            "Phishing is a type of cyberattack where someone pretends to be a trusted person or company to trick you into revealing personal info like passwords or bank details.",
            "Phishing often comes as fake emails, messages, or websites that look real but are designed to steal your private information.",
            "Hackers use phishing to get people to click on links or download files that capture your sensitive data without you realizing it."
        }
    },
    {
        "password safety", new List<string>
        {
            "Password safety means using strong, unique passwords that are hard to guess and different for every account.",
            "To keep your passwords safe, use a mix of letters, numbers, and symbols, and avoid using personal details like your name or birthday.",
            "Never share your passwords with anyone and consider using a password manager to store them securely."
        }
    },
    {
        "safe browsing", new List<string>
        {
            "Safe browsing means being cautious online—only visiting trusted websites, avoiding suspicious links, and using antivirus software.",
            "It’s about protecting yourself from online threats like viruses, scams, and phishing by staying informed and alert.",
            "Using secure websites (look for 'https') and keeping your browser and security software updated are key parts of browsing safely."
        }
    },
    {
        "social engineering", new List<string>
        {
            "Social engineering is when someone tricks or manipulates you into revealing private information or doing something unsafe.",
            "Unlike hacking through code, social engineering targets people through lies or emotional manipulation to gain access to accounts or systems.",
            "An example is someone pretending to be tech support and asking for your password—they're not hacking your system, they're hacking you."
        }
    },
    {
        "malware", new List<string>
        {
            "Malware stands for 'malicious software'—programs designed to harm your device, steal information, or spy on your activity.",
            "Common types of malware include viruses, worms, spyware, and trojans—all of which can damage or take control of your system.",
            "Malware can be hidden in downloads, email attachments, or fake websites—always scan files and browse carefully."
        }
    },
    {
        "ransomware", new List<string>
        {
            "Ransomware is a dangerous type of malware that locks your files and demands a payment (ransom) to unlock them.",
            "It encrypts your files, making them unreadable, and shows a message asking you to pay money (often in cryptocurrency) to get them back.",
            "Even if you pay, there’s no guarantee the attacker will give you access—backing up your files regularly is the best protection."
        }
    }
        };

        // Dictionary of mood responses
        private readonly Dictionary<List<string>, List<string>> moodResponses =
            new Dictionary<List<string>, List<string>>
{
    {
        new List<string> {"confused", "uncertain", "unsure", "lost" },
        new List<string>
        {
            "No need to be confused, let me break it down for you.",
            "Sounds like this one’s tricky — I’ll simplify it.",
            "Totally okay to be unsure! Let’s work through it together.",
            "This can be a confusing topic, but I’ve got your back.",
            "Let’s make it clear step by step."
        }
    },
    {
        new List<string> { "happy", "excited", "cheerful", "enthusiastic" },
        new List<string>
        {
            "Love that energy! Let’s dive in!",
            "You seem excited — that’s awesome!",
            "Great to see your enthusiasm! Here’s the scoop.",
            "Feeling positive? Me too! Let’s go.",
            "Let’s keep the good vibes going while we tackle this."
        }
    },
    {
        new List<string> { "anxious", "worried", "nervous", "tense", "scary" },
        new List<string>
        {
            "Don’t worry, I’ll walk you through this.",
            "It’s normal to feel anxious — let's take it slow.",
            "You’ve got this. I’ll make it easier.",
            "No stress — we’ll break it into bite-sized bits.",
            "I’m here to help. One step at a time."
        }
    },
    {
        new List<string> {"frustrated", "angry", "upset", "annoyed" },
        new List<string>
        {
            "Frustration happens. Let’s try a different way.",
            "Hang in there — I’ll explain it more clearly.",
            "Let’s clear things up together, no pressure.",
            "Sorry it’s been tough. I’m here to help!",
            "Let’s work through that frustration one step at a time."
        }
    },
    {
        new List<string> {"neutral", "meh", "okay", "fine" },
        new List<string>
        {
            "Alright, let’s keep it chill and learn something cool.",
            "No worries, here’s a simple breakdown.",
            "Whether you're curious or just cruising, I’ve got info for you.",
            "Gotcha — here’s the info without the fluff.",
            "Let’s keep it simple and clear."
        }
    },
    {
        new List<string> {"thinking", "curious", "wondering", "interested" },
        new List<string>
        {
            "Great question — let's explore it!",
            "Curious minds make strong learners.",
            "Let’s satisfy that curiosity with a solid answer.",
            "Love your interest! Here's what you need to know.",
            "You're asking the right questions — let's unpack it."
        }
    }
};

        // List of possible follow-up questions
        private readonly List<string> followUps =
            new List<string>()
            {
            "Don't understand",
            "Can you explain further",
            "Can you elaborate",
            "What do you mean",
            "Go on",
            "Tell me more",
            "Why",
            "Do not understand",
            "Make sense",
            "Do not get it",
            "Don't get it",
            };

        // List of error responses
        private readonly List<string> errorResponses =
            new List<string>()
            {
                "Apologies but I don't think I know the answer to your question.",
                "Do you want to try that again?",
                "I don't understand what you're saying.",
                "I don't know what you mean by that.",
                "Can you rephrase that?"
            };

        // List of unknown topic responses
        private readonly List<string> unknownTopicResponses = new List<string>()
        {
            "Yikes, it seems I do not have information pertaining to that topic at the moment.",
            "I am not sure about that, but I can help you with other topics.",
            "I don't have information on that topic, but I can help you with other cybersecurity topics.",
            "Hmmm, I'm looking through my files right now, and I do not have anything that could help you at the moment.",
            "Jissie bru, it doesn't look laik I can help you raait now, I'm running low on brannewyn, gotta go buy another bottle.",
            "Chimpanizini bananini, what the sigma are you talking about."
        };

        // List of favourite topic acknowledgements
        private readonly List<string> favouriteTopicAcknowledgements = new List<string>()
        {
            "Ah, your favourite topic — {0}! Let’s dive into it. 😎",
            "Looks like we’re talking about {0} again — love that you're consistent! 🔐",
            "{0}, your favourite, huh? You’re really into this topic! 🤓",
            "Back to your fav: {0}! Let’s explore it some more. 🧐",
            "You’re asking about {0}, your top pick! Let’s unpack it. 🧠",
            "Oooh, {0} again? Clearly a passion area for you. Let’s get into it. 🔍",
            "Nice, {0} — you seem to like this one! 😁",
            "We're back on {0}, your go-to topic! Great choice. 🔄",
            "Right on! {0} — always a solid topic to revisit. ✔️",
            "Can’t get enough of {0}, can you? I like that energy. 🚀"
        };

        // List of response phrases
        private readonly List<string> responsePhrases = new List<string>
        {
            // For questions
            "That is a great question {0}.",
            "I'm glad you're interested in this {0}.",
            "I can help you with that {0}.",
            "To answer your question {0}.",
            "Let me break it down for you {0}.",
            "Great question as always, {0}.",
            "You’ve got a sharp eye, {0}!",
            "Here's what you need to know {0}.",
            "Let’s explore that, {0}.",

            // For statements or observations
            "That's an important point, {0}.",
            "Interesting observation, {0}. Let’s talk about it.",
            "That's something many people wonder about, {0}.",
            "I see where you're coming from, {0}.",
            "You're absolutely right to bring that up, {0}.",
            "Let's dive deeper into that, {0}.",
            "Thanks for sharing your thoughts, {0}.",
            "Let’s unpack that together, {0}.",
            "This topic really matters, {0} — here's why."
        };

        // frames for eye animation
        // P.S. mad resepct to acii artists, not sure how you guys do this but this is some tough work
        private readonly string[] asciiFrames =
        {
            //eye is closed
            "@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@",
            //eye is open, looking straight (AI was used to generate this frame)
            "@@@@@@@@@@@@@@@@@@@@@%%%%%%%@%%@@%@@@@@@@@@@%@%%%%%%%@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@%%%%%%%%@@@@@@@@@@@@@%%@%@%@%@@@@@@@@@%@%@@%@@@@@@@@@@" +
            "\n@@@@@@@@@%%%%%@%@@@@@@%%%%%###########***#####%%#%%%%%%@@@@@@@@@@@" +
            "\n@@@@@@%%%%%%@@@@@@@@%%###***#%@%%%%%%%%%#+*+*****#*##%%%%%%%@@@@@@" +
            "\n@@@@@%%%%@@@%%@@@%%#*++++++%%%%%%%%%%%%%%*++++++=+***###%%%%@@@@@@" +
            "\n@@@@%%%@@@%%%@%%%*+======+%%%%%%%@%%%%%%%%*=======++++*###%%%%@@@@" +
            "\n@@@@%%@@%%%@@%%#+========#%%%#%@@@@@@%%#%%#==========+++*###%%@@@@" +
            "\n@@@@@@@%%%@@%#+======-===#%%%%%%@@@@%#%#%%#====----===++**##%%%@@@" +
            "\n@@@@@@@%%@@%#+=====-=-=-==%%%###%%%%%*##%%*-===----=-==++*##%%%@@@" +
            "\n@@@@@@%@%@%%*+=====-===-=-+%%########*#%#+=-=-=--=-====+**#%%%@@@@" +
            "\n@@@@@@@@@%%#++++============*########**+=============+++*#%%%%@@@@" +
            "\n@@@@@@@@@%%%#**++=++===========+++++===============+++*#%%%%%%@@@@" +
            "\n@@@@@@@@@@%%%*****+++==+=+=+=+====+=+=+=+=++=+=++++**#%%%%%%%%@@@@" +
            "\n@@@@@@@@@@@@%%###****+*++++*+*+*+*++++*+*+*++**###%%%%%%%%%%@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@%%%###*#*##*#*#*#**#*######%%%%%%@%%%%@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@%@%@%%%%@%@%@%@@@@@@@@@@%@%@@@@@@@@@@@@@",
            //eye looks left (I manually moved the pupil-iris complex to the left)
            "@@@@@@@@@@@@@@@@@@@@@%%%%%%%@%%@@%@@@@@@@@@@%@%%%%%%%@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@%%%%%%%%@@@@@@@@@@@@@%%@%@%@%@@@@@@@@@%@%@@%@@@@@@@@@@" +
            "\n@@@@@@@@@%%%%%@%@@@@@@%%%%%###########***#####%%#%%%%%%@@@@@@@@@@@" +
            "\n@@@@@@%%%%%%@@@@@@@@%%###***#%@%%%%%#+*+*******#*##%%%%%%%%%@@@@@@" +
            "\n@@@@@%%%%@@@%%@@@%%#*++++%%%%%%%%%%%%%%*++++++++=+***###%%%%@@@@@@" +
            "\n@@@@%%%@@@%%%@%%%*+====+%%%%%%%@%%%%%%%%*=========++++*###%%%%@@@@" +
            "\n@@@@%%@@%%%@@%%#+==-===#%%%#%@@@@@@%%#%%#============+++*###%%@@@@" +
            "\n@@@@@@@%%%@@%#+===-====*%%%%%@@@@%#%#%%#====-----====++**##%%%@@@@" +
            "\n@@@@@@@%%@@%#+==--=====####%%%%%*##%%*#=====----=--===++*##%%%@@@@" +
            "\n@@@@@@%@%@%%*+==========+%%#####*#%#+#-=-=--=-=-======+#%%%@@@@@@@" +
            "\n@@@@@@@@@%%#++++==========*########**+===============+++*#%%%%@@@@" +
            "\n@@@@@@@@@%%%#**++=++===========+++++===============+++*#%%%%%%@@@@" +
            "\n@@@@@@@@@@%%%*****+++==+=+=+=+====+=+=+=+=++=+=++++**#%%%%%%%%@@@@" +
            "\n@@@@@@@@@@@@%%###****+*++++*+*+*+*++++*+*+*++**###%%%%%%%%%%@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@%%%###*#*##*#*#*#**#*######%%%%%%@%%%%@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@%@%@%%%%@%@%@%@@@@@@@@@@%@%@@@@@@@@@@@@@",
            //eye looks right (I manually moved the pupil-iris complex to the right)
            "@@@@@@@@@@@@@@@@@@@@@%%%%%%%@%%@@%@@@@@@@@@@%@%%%%%%%@@@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@%%%%%%%%@@@@@@@@@@@@@%%@%@%@%@@@@@@@@@%@%@@%@@@@@@@@@@" +
            "\n@@@@@@@@@%%%%%@%@@@@@@%%%%%###########***#####%%#%%%%%%@@@@@@@@@@@" +
            "\n@@@@@@%%%%%%@@@@@@@@%%###******#%@%%%%%%%%%#+*+**#*##%%%%%%%@@@@@@" +
            "\n@@@@@%%%%@@@%%@@@%%#*+++++++++%%%%%%%%%%%%%%*+++=+***###%%%%@@@@@@" +
            "\n@@@@%%%@@@%%%@%%%*+=========+%%%%%%%@%%%%%%%%*====++++*###%%%%@@@@" +
            "\n@@@@%%@@%%%@@%%#+===========#%%%#%@@@@@@%%#%%#=======+++*###%%@@@@" +
            "\n@@@@@@@%%%@@%#+======----===#%%%%%%@@@@%#%#%%#====-===++**##%%%@@@" +
            "\n@@@@@@@%%@@%#+=====--=---=-==%%%###%%%%%*##%%*-===-=-==++*##%%%@@@" +
            "\n@@@@@@%@%@%%*+=====-====-=-=-+%%########*#%#+=-=-=-====+**#%%%@@@@" +
            "\n@@@@@@@@@%%#++++===============*########**+==========+++*#%%%%@@@@" +
            "\n@@@@@@@@@%%%#**++=++==============+++++============+++*#%%%%%%@@@@" +
            "\n@@@@@@@@@@%%%*****+++==+=+=+=+====+=+=+=+=++=+=++++**#%%%%%%%%@@@@" +
            "\n@@@@@@@@@@@@%%###****+*++++*+*+*+*++++*+*+*++**###%%%%%%%%%%@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@%%%###*#*##*#*#*#**#*######%%%%%%@%%%%@@@@@@@@@@@" +
            "\n@@@@@@@@@@@@@@@@@@@@@@@@@@%@%@%%%%@%@%@%@@@@@@@@@@%@%@@@@@@@@@@@@@"

        };

        // List of cybersecurity related tasks (AI-generated)
        private readonly Dictionary<string, string> cybersecTasks = new Dictionary<string, string>
{
    {
        "Update Software",
        "Ensure all applications and operating systems are updated to the latest versions to patch security vulnerabilities."
    },
    {
        "Change Passwords",
        "Change passwords regularly for important accounts and ensure they are strong and unique."
    },
    {
        "Enable Two-Factor Authentication",
        "Set up 2FA on all accounts that support it to add an extra layer of protection."
    },
    {
        "Backup Data",
        "Create secure backups of important data either to the cloud or an external drive."
    },
    {
        "Check for Phishing Emails",
        "Carefully review inbox for any suspicious or unexpected emails that could be phishing attempts."
    },
    {
        "Review Account Activity",
        "Check recent login activity on major accounts to spot any unauthorized access."
    },
    {
        "Install Antivirus Software",
        "Ensure up-to-date antivirus software is running on all devices."
    },
    {
        "Run a Full Virus Scan",
        "Perform a complete scan of the system to detect any hidden malware."
    },
    {
        "Secure Wi-Fi Network",
        "Change Wi-Fi password regularly and use WPA3 encryption if available."
    },
    {
        "Delete Unused Accounts",
        "Identify and remove accounts no longer used to reduce exposure online."
    },
    {
        "Educate Yourself on Phishing",
        "Spend time reading or watching content to learn how to spot phishing attacks and improve protection."
    },
    {
        "Review App Permissions",
        "Go through permissions granted to mobile apps and revoke any unnecessary ones."
    },
    {
        "Use a Password Manager",
        "Set up and use a trusted password manager to securely store credentials."
    },
    {
        "Enable Firewall",
        "Make sure the operating system's firewall is turned on and properly configured."
    },
    {
        "Test Your Backups",
        "Verify that backup files are accessible and restorable when needed."
    },
    {
        "Perform a Dark Web Scan",
        "Use trusted services to check if personal data has been exposed on the dark web."
    },
    {
        "Secure Social Media",
        "Review privacy settings on social media and limit public exposure of information."
    },
    {
        "Uninstall Unused Software",
        "Remove software no longer used to reduce potential security risks."
    },
    {
        "Encrypt Sensitive Files",
        "Apply encryption to files or folders containing personal or financial information to keep them safe."
    },
    {
        "Review Browser Extensions",
        "Audit and remove browser extensions that are unused or untrusted."
    }
};

        // Creates a random number each time it is called
        private readonly Random random = new Random();
        public ChatbotWorkerClass()
        {

        }

        public List<Task> GetTasks()
        {
            return tasks;
        }

        public void HandleUserInput(TextBox txtUserInput, RichTextBox rtbOutput)
        {
            // in the case a user needs to set a reminder
            if (TM.waitingForReminder)
            {
                TM.HandleReminderInput(txtUserInput.Text.Trim());
                txtUserInput.Clear();
                return;
            }
            string message = txtUserInput.Text.Trim();
            rtbOutput.AppendText("You: " + message + "\n\n");
            txtUserInput.Clear();

            if (string.IsNullOrWhiteSpace(message)) return;

            // 1) Exit check
            if (message.Equals("quit", StringComparison.OrdinalIgnoreCase) || message.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Application.Exit();
                return;
            }

            // 2) Follow-up check
            bool followUpFound = followUps.Any(f => message.IndexOf(f, StringComparison.OrdinalIgnoreCase) >= 0);

            if (followUpFound && currentTopic != null)
            {
                if (simpleExplanations.ContainsKey(currentTopic))
                {
                    rtbOutput.AppendText("🤖:  " + randomResponse(simpleExplanations[currentTopic]) + "\n\n");
                }
                else if (triggerResponses.ContainsKey(currentTopic))
                {
                    rtbOutput.AppendText("🤖:  " + randomResponse(triggerResponses[currentTopic]) + "\n\n");
                }
                else
                {
                    rtbOutput.AppendText("🤖:  " + randomResponse(unknownTopicResponses) + "\n\n");
                }
                return;
            }

            // 3) Task creation
            if (message.IndexOf("add task", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                TM.addTask(message, tasks, cybersecTasks, rtbOutput, txtUserInput);
                return;
            }

            // 4) Trigger response logic
            bool triggerFound = false;
            foreach (var trigger in triggerResponses.Keys)
            {
                if (message.IndexOf(trigger, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    currentTopic = trigger;
                    triggerFound = true;

                    string moodResponse = getMoodResponse(message);
                    if (!string.IsNullOrEmpty(moodResponse))
                    {
                        rtbOutput.AppendText("🤖:  " + moodResponse + "\n\n");
                    }

                    if (string.Equals(trigger, favTopic, StringComparison.OrdinalIgnoreCase))
                    {
                        string favTopicAcknowledgement =
                            string.Format(randomResponse(favouriteTopicAcknowledgements), favTopic);

                        rtbOutput.AppendText("🤖:  " + favTopicAcknowledgement + "\n\n");
                    }

                    string fullResponse = $"{string.Format(randomResponse(responsePhrases), name)} {randomResponse(triggerResponses[trigger])}";
                    rtbOutput.AppendText("🤖:  " + fullResponse + "\n\n");
                    break;
                }
            }

            if (!triggerFound)
            {
                rtbOutput.AppendText("🤖:  " + randomResponse(errorResponses) + "\n\n");
            }
        }


        private string randomResponse(List<string> responses)
        {
            int index = random.Next(responses.Count);
            return responses[index]; // returns the response at the index
        }

        private string getMoodResponse(string userInput)
        {
            foreach (var moodList in moodResponses)
            {
                foreach (var mood in moodList.Key)
                {
                    if (userInput.IndexOf(mood, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return randomResponse(moodList.Value);
                    }
                }
            }
            return null;
        }

    }
}
