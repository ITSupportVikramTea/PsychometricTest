using PsychoTest.Models;

namespace PsychoTest.Data
{
    // Seed data: two IT assessments (English + Hindi). Edit/replace questions from the admin panel.
    public static class Seed
    {
        record Q(string C, string En, string Hi, string[] O, int Ok, string? Code = null, string[]? OHi = null);
        static Q Mk(string c, string en, string hi, string[] o, int ok, string? code = null, string[]? ohi = null) => new(c, en, hi, o, ok, code, ohi);

        static readonly string[][] PairsHi = {
            new[]{"Integrity","मैं कठिन परिस्थिति में भी सच बोलता हूँ।","मैं कभी-कभी सच छिपा लेता हूँ ताकि बात न बिगड़े।"},
            new[]{"Integrity","मैं नियमों का पालन तब भी करता हूँ जब कोई देख न रहा हो।","मैं मौका देखकर नियमों में ढील ले लेता हूँ।"},
            new[]{"Conflict Management","टीम में मतभेद होने पर मैं दोनों पक्षों की बात सुनता हूँ।","मतभेद होने पर मैं उससे दूर रहना पसंद करता हूँ।"},
            new[]{"Conflict Management","मैं विवाद को बढ़ने से पहले ही सुलझा लेता हूँ।","मैं विवाद के अपने-आप शांत होने का इंतज़ार करता हूँ।"},
            new[]{"People Management","मैं टीम के हर सदस्य को उसकी क्षमता के अनुसार काम सौंपता हूँ।","मैं ज़्यादातर काम खुद कर लेना पसंद करता हूँ।"},
            new[]{"People Management","मैं नियमित रूप से टीम को फ़ीडबैक देता हूँ।","मैं फ़ीडबैक तभी देता हूँ जब कोई गलती हो जाए।"},
            new[]{"Lead by Example","मैं जो टीम से अपेक्षा करता हूँ, पहले खुद करके दिखाता हूँ।","मैं निर्देश देने पर ध्यान देता हूँ, खुद करने पर नहीं।"},
            new[]{"Lead by Example","मैं अपने व्यवहार से दूसरों के लिए मिसाल बनना चाहता हूँ।","मुझे इस बात की ज़्यादा चिंता नहीं रहती कि दूसरे मुझे कैसे देखते हैं।"},
            new[]{"Innovation","मैं काम करने के नए तरीके खोजता रहता हूँ।","मैं आज़माए हुए पुराने तरीकों पर ही टिके रहना पसंद करता हूँ।"},
            new[]{"Innovation","मैं टीम के नए सुझावों को खुले मन से अपनाता हूँ।","नए सुझाव मुझे अक्सर काम में बाधा लगते हैं।"},
            new[]{"Customer Service Orientation","मैं ग्राहक की शिकायत पर तुरंत कार्रवाई करता हूँ।","मैं शिकायत को बाकी ज़रूरी कामों के बाद देखता हूँ।"},
            new[]{"Customer Service Orientation","मैं ग्राहक की ज़रूरत समझने के लिए अतिरिक्त समय देता हूँ।","मैं ग्राहक की माँग जितनी कही गई हो, उतनी ही पूरी करता हूँ।"},
            new[]{"Planning and Organizing","मैं दिन शुरू करने से पहले अपने काम की योजना बना लेता हूँ।","मैं ज़रूरत के हिसाब से काम तय करना पसंद करता हूँ।"},
            new[]{"Planning and Organizing","मैं प्राथमिकता के आधार पर अपने काम क्रमबद्ध करता हूँ।","मैं जो काम सामने आए, उसे पहले निपटा देता हूँ।"},
            new[]{"Process Adherence","मैं तय प्रक्रिया का पालन करता हूँ, भले ही उसमें अधिक समय लगे।","नतीजा मिले तो प्रक्रिया छोटी की जा सकती है।"},
            new[]{"Process Adherence","मैं टीम को नियमों के पीछे का कारण समझाता हूँ।","मेरा मानना है कि नियम बस पालन के लिए होते हैं, समझाने के लिए नहीं।"},
            new[]{"Stakeholder Management","मैं संबंधित लोगों से नियमित संपर्क में रहता हूँ।","मैं ज़रूरत पड़ने पर ही दूसरों से संपर्क करता हूँ।"},
            new[]{"Stakeholder Management","मैं काम शुरू करने से पहले सभी संबंधित लोगों को साथ लेता हूँ।","मैं पहले काम पूरा कर लेता हूँ, फिर सबको बताता हूँ।"},
            new[]{"Negotiation","बातचीत में मैं ऐसा हल खोजता हूँ जिसमें दोनों पक्षों का लाभ हो।","बातचीत में मेरा लक्ष्य अपनी बात मनवाना होता है।"},
            new[]{"Negotiation","मैं बातचीत से पहले दूसरे पक्ष की ज़रूरतें समझ लेता हूँ।","मैं बातचीत में सीधे अपनी शर्तें रख देता हूँ।"},
            new[]{"Locus of Control","मैं अपने फ़ैसलों और उनके नतीजों की ज़िम्मेदारी खुद लेता हूँ।","नतीजे अक्सर परिस्थितियों पर निर्भर करते हैं।"},
            new[]{"Locus of Control","गलती होने पर मैं उसे तुरंत सुधारने की कोशिश करता हूँ।","गलती होने पर मैं कारण समझाने पर ज़्यादा ध्यान देता हूँ।"},
            new[]{"Dependability","मैं काम की छोटी-छोटी बातों पर भी ध्यान देता हूँ।","मैं मुख्य बातों पर ध्यान देता हूँ, छोटी बातें छोड़ देता हूँ।"},
            new[]{"Dependability","मैं जो वादा करता हूँ, समय पर पूरा करता हूँ।","वादा करने के बाद परिस्थिति बदलने पर मैं उसे टाल देता हूँ।"},
            new[]{"Strategic Orientation","मैं कोई भी फ़ैसला लेने से पहले उसके लंबे समय के असर के बारे में सोचता हूँ।","मैं ऐसे फ़ैसले लेता हूँ जिनसे तुरंत नतीजा मिले।"},
            new[]{"Strategic Orientation","मैं भविष्य की चुनौतियों के लिए पहले से योजना रखता हूँ।","मैं चुनौती आने पर उसका हल निकालना पसंद करता हूँ।"},
        };

        static readonly string[][] PairsEn = {
            new[]{"I tell the truth even in difficult situations.","I sometimes hide facts so that things do not go wrong."},
            new[]{"I follow rules even when no one is watching.","I relax the rules when I get a chance."},
            new[]{"When team members disagree, I listen to both sides.","When there is disagreement, I prefer to stay away from it."},
            new[]{"I settle a dispute before it grows.","I wait for a dispute to calm down by itself."},
            new[]{"I give each team member work that suits their ability.","I prefer to do most of the work myself."},
            new[]{"I give my team regular feedback.","I give feedback only when a mistake happens."},
            new[]{"I first do myself what I expect from the team.","I focus on giving instructions, not on doing."},
            new[]{"I want to be an example for others through my behaviour.","I do not worry much about how others see me."},
            new[]{"I keep looking for new ways of working.","I prefer to stick to proven old methods."},
            new[]{"I accept new suggestions from the team with an open mind.","New suggestions often feel like a hindrance to the work."},
            new[]{"I act immediately on a customer's complaint.","I look at a complaint after other important work."},
            new[]{"I spend extra time to understand a customer's need.","I fulfil only as much as the customer has asked."},
            new[]{"I plan my work before starting the day.","I prefer to decide the work as needed."},
            new[]{"I arrange my tasks in order of priority.","I finish whatever task comes up first."},
            new[]{"I follow the set process even if it takes more time.","If the result is achieved, the process can be shortened."},
            new[]{"I explain the reason behind the rules to my team.","I believe rules are only to be followed, not explained."},
            new[]{"I stay in regular touch with the people concerned.","I contact others only when needed."},
            new[]{"I involve all concerned people before starting work.","I finish the work first and then tell everyone."},
            new[]{"In a discussion I look for a solution that benefits both sides.","In a discussion my aim is to get my point accepted."},
            new[]{"I understand the other side's needs before a discussion.","I put my conditions straight into the discussion."},
            new[]{"I take responsibility for my decisions and their results.","Results often depend on circumstances."},
            new[]{"When I make a mistake I try to correct it immediately.","When I make a mistake I focus more on explaining the reason."},
            new[]{"I pay attention even to small details of the work.","I focus on the main points and leave out small details."},
            new[]{"I complete on time what I promise.","If circumstances change after a promise, I postpone it."},
            new[]{"Before any decision I think about its long-term impact.","I make decisions that give an immediate result."},
            new[]{"I keep a plan ready for future challenges.","I prefer to find a solution when a challenge arrives."},
        };
        static readonly string[] PairComp = { "Integrity","Integrity","Conflict Management","Conflict Management","People Management","People Management","Lead by Example","Lead by Example","Innovation","Innovation","Customer Service Orientation","Customer Service Orientation","Planning and Organizing","Planning and Organizing","Process Adherence","Process Adherence","Stakeholder Management","Stakeholder Management","Negotiation","Negotiation","Locus of Control","Locus of Control","Dependability","Dependability","Strategic Orientation","Strategic Orientation" };

        // ---------------- Core Java (15) ----------------
        static readonly Q[] Java = {
            Mk("Java Fundamentals","Which keyword is used to inherit a class in Java?","Java में किसी class को inherit करने के लिए कौन-सा keyword उपयोग होता है?",new[]{"extends","implements","inherits","super"},0),
            Mk("Java Fundamentals","Which of the following is NOT a primitive data type in Java?","इनमें से कौन-सा Java का primitive data type नहीं है?",new[]{"String","int","boolean","char"},0),
            Mk("Java Fundamentals","What is the output of this code?","इस code का output क्या होगा?",new[]{"3.33","3","4","3.0"},1,"""
int a = 10;
int b = 3;
System.out.println(a / b);
"""),
            Mk("Java Fundamentals","What is the default value of an int instance variable in Java?","Java में int instance variable की default value क्या होती है?",new[]{"0","null","undefined","-1"},0),
            Mk("OOP and Collections","Which collection does NOT allow duplicate elements?","कौन-सा collection duplicate elements की अनुमति नहीं देता?",new[]{"ArrayList","LinkedList","HashSet","Vector"},2),
            Mk("OOP and Collections","Which keyword prevents a method from being overridden?","कौन-सा keyword किसी method को override होने से रोकता है?",new[]{"static","abstract","final","const"},2),
            Mk("OOP and Collections","What is the output of this code?","इस code का output क्या होगा?",new[]{"true","false","Compile error","hello"},1,"""
String s1 = new String("hello");
String s2 = new String("hello");
System.out.println(s1 == s2);
"""),
            Mk("OOP and Collections","Which interface is used to go through the elements of a collection one by one?","Collection के elements पर एक-एक करके चलने (iterate) के लिए कौन-सा interface उपयोग होता है?",new[]{"Comparable","Iterator","Runnable","Serializable"},1),
            Mk("OOP and Collections","Which of the following is a checked exception?","इनमें से कौन-सी checked exception है?",new[]{"NullPointerException","ArithmeticException","IOException","ArrayIndexOutOfBoundsException"},2),
            Mk("OOP and Collections","Which statement about an abstract class in Java is correct?","Java में abstract class के बारे में कौन-सा कथन सही है?",
                new[]{"It can be instantiated directly","It can have both abstract and concrete methods","It cannot have constructors","All its methods must be abstract"},1,null,
                new[]{"इसका सीधे object बनाया जा सकता है","इसमें abstract और concrete दोनों methods हो सकते हैं","इसमें constructor नहीं हो सकता","इसके सभी methods abstract होने चाहिए"}),
            Mk("Java Fundamentals","What does JVM stand for?","JVM का full form क्या है?",new[]{"Java Variable Machine","Java Virtual Machine","Java Verified Module","Joint Virtual Memory"},1),
            Mk("Java Fundamentals","Which block always executes, whether or not an exception occurs?","कौन-सा block exception आए या न आए, हमेशा execute होता है?",new[]{"try","catch","finally","throw"},2),
            Mk("Java Fundamentals","What does the static keyword mean for a method?","किसी method के लिए static keyword का क्या अर्थ है?",
                new[]{"It belongs to the class, not to an object","It can only be called by objects","It cannot take parameters","It runs automatically"},0,null,
                new[]{"यह class से जुड़ा होता है, object से नहीं","इसे केवल objects ही call कर सकते हैं","इसमें parameters नहीं हो सकते","यह अपने-आप चलता है"}),
            Mk("OOP and Collections","Which statement about HashMap is correct?","HashMap के बारे में कौन-सा कथन सही है?",
                new[]{"It allows one null key","It is synchronized by default","It keeps entries sorted by key","It does not allow null values"},0,null,
                new[]{"यह एक null key की अनुमति देता है","यह default रूप से synchronized होता है","यह entries को key के अनुसार sorted रखता है","यह null values की अनुमति नहीं देता"}),
            Mk("Java Fundamentals","What is the output of this code?","इस code का output क्या होगा?",new[]{"10","11","12","13"},2,"""
int i = 5;
int j = i++ + ++i;
System.out.println(j);
"""),
        };

        // ---------------- C# / .NET (15) ----------------
        static readonly Q[] Net = {
            Mk("C# Fundamentals","In C#, which symbol is used to inherit from a base class?","C# में किसी class को inherit करने के लिए कौन-सा symbol उपयोग होता है?",new[]{":","extends","->","inherits"},0),
            Mk("C# Fundamentals","Which of the following is a value type in C#?","इनमें से कौन-सा C# में value type है?",new[]{"string","class","struct","object"},2),
            Mk("ASP.NET Core and EF","What does async/await mainly help with?","async/await मुख्य रूप से किसमें मदद करता है?",
                new[]{"Making CPU calculations faster","Non-blocking asynchronous operations","Memory management","Creating threads manually"},1,null,
                new[]{"CPU गणना तेज़ करने में","Non-blocking asynchronous operations में","Memory management में","Threads हाथ से बनाने में"}),
            Mk("C# Fundamentals","What does LINQ stand for?","LINQ का full form क्या है?",new[]{"Language Integrated Query","Linked Index Query","Logical Inline Query","List Integrated Queue"},0),
            Mk("C# Fundamentals","What is the output of this code?","इस code का output क्या होगा?",new[]{"1","2","3","4"},1,"""
Console.WriteLine(17 % 5);
"""),
            Mk("ASP.NET Core and EF","In ASP.NET Core, what is the component that runs code before/after the endpoint in the request pipeline called?","ASP.NET Core में request pipeline में endpoint से पहले/बाद में code चलाने वाला component क्या कहलाता है?",new[]{"Middleware","Entity","Razor","Cookie"},0),
            Mk("ASP.NET Core and EF","In Entity Framework Core, which method saves changes to the database?","Entity Framework Core में database में बदलाव save करने के लिए कौन-सा method उपयोग होता है?",new[]{"Commit()","SaveChanges()","Update()","Flush()"},1),
            Mk("C# Fundamentals","Which keyword prevents a C# class from being inherited?","C# में किसी class को inherit होने से रोकने के लिए कौन-सा keyword उपयोग होता है?",new[]{"final","sealed","readonly","private"},1),
            Mk("ASP.NET Core and EF","What is Dependency Injection?","Dependency Injection क्या है?",
                new[]{"A design pattern where an object's dependencies are provided from outside","A way to inject SQL into a query","A type of loop","A debugging tool"},0,null,
                new[]{"एक design pattern जिसमें किसी object की dependencies बाहर से दी जाती हैं","Query में SQL डालने का तरीका","एक प्रकार का loop","एक debugging tool"}),
            Mk("C# Fundamentals","Which collection is used to store key/value pairs in C#?","C# में key/value pairs store करने के लिए कौन-सा collection उपयोग होता है?",new[]{"List<T>","Dictionary<TKey, TValue>","HashSet<T>","Queue<T>"},1),
            Mk("ASP.NET Core and EF","Which HTTP method is normally used to create a new resource in a REST API?","REST API में नया resource बनाने के लिए सामान्यतः कौन-सा HTTP method उपयोग होता है?",new[]{"GET","POST","DELETE","HEAD"},1),
            Mk("C# Fundamentals","Which statement about string in C# is correct?","C# में string के बारे में कौन-सा कथन सही है?",
                new[]{"Strings are mutable","Strings are immutable","string is a value type","Strings cannot be compared"},1,null,
                new[]{"Strings mutable होते हैं","Strings immutable होते हैं","string एक value type है","Strings की तुलना नहीं की जा सकती"}),
            Mk("ASP.NET Core and EF","Which attribute marks a controller action as handling HTTP GET requests?","ASP.NET Core controller में HTTP GET request संभालने वाली action को किस attribute से चिह्नित किया जाता है?",new[]{"[HttpGet]","[Get]","[GetMethod]","[Route(Get)]"},0),
            Mk("C# Fundamentals","What is the output of this code?","इस code का output क्या होगा?",new[]{"4","6","10","2"},1,"""
var list = new List<int> { 1, 2, 3, 4 };
var r = list.Where(n => n % 2 == 0).Sum();
Console.WriteLine(r);
"""),
            Mk("C# Fundamentals","Which keyword automatically releases unmanaged resources at the end of a block?","Block खत्म होने पर unmanaged resources अपने-आप release करने के लिए कौन-सा keyword उपयोग होता है?",new[]{"using","lock","checked","fixed"},0),
        };

        // ---------------- SQL (10) ----------------
        static readonly Q[] Sql = {
            Mk("SQL Queries","Which SQL statement is used to retrieve data from a database?","Database से data पाने के लिए कौन-सा SQL statement उपयोग होता है?",new[]{"SELECT","GET","FETCH","EXTRACT"},0),
            Mk("SQL Queries","Which clause is used to filter rows AFTER grouping?","Grouping के बाद rows को filter करने के लिए कौन-सा clause उपयोग होता है?",new[]{"WHERE","HAVING","ORDER BY","FROM"},1),
            Mk("SQL Queries","Which join returns all rows from the left table and the matching rows from the right table?","कौन-सा join left table की सभी rows और right table की matching rows देता है?",new[]{"INNER JOIN","LEFT JOIN","RIGHT JOIN","CROSS JOIN"},1),
            Mk("SQL Queries","What does COUNT(*) return?","COUNT(*) क्या return करता है?",
                new[]{"Number of columns","Number of rows","Sum of values","Number of distinct values"},1,null,
                new[]{"Columns की संख्या","Rows की संख्या","Values का योग","Distinct values की संख्या"}),
            Mk("Database Design","Which constraint uniquely identifies each row in a table and does not allow NULL?","कौन-सा constraint table की हर row को unique रूप से पहचानता है और NULL की अनुमति नहीं देता?",new[]{"FOREIGN KEY","PRIMARY KEY","CHECK","DEFAULT"},1),
            Mk("SQL Queries","Which keyword removes duplicate rows from the result?","Result से duplicate rows हटाने के लिए कौन-सा keyword उपयोग होता है?",new[]{"UNIQUE","DISTINCT","DIFFERENT","REMOVE"},1),
            Mk("Database Design","Which command quickly removes all rows from a table, keeps the table structure and cannot use a WHERE clause?","कौन-सा command table की सभी rows तेज़ी से हटाता है, table की structure रखता है और WHERE clause नहीं ले सकता?",new[]{"DELETE","DROP","TRUNCATE","REMOVE"},2),
            Mk("SQL Queries","For a table Employee(Id, Name, Salary), which query returns the highest salary?","Employee(Id, Name, Salary) table में सबसे ज़्यादा salary पाने के लिए कौन-सी query सही है?",
                new[]{"SELECT TOP Salary FROM Employee;","SELECT MAX(Salary) FROM Employee;","SELECT HIGH(Salary) FROM Employee;","SELECT Salary FROM Employee ORDER BY Salary;"},1),
            Mk("Database Design","What does a FOREIGN KEY do?","FOREIGN KEY क्या करता है?",
                new[]{"Encrypts the column","Links a column to the primary key of another table","Sorts the table","Deletes duplicate rows"},1,null,
                new[]{"Column को encrypt करता है","Column को दूसरे table की primary key से जोड़ता है","Table को sort करता है","Duplicate rows हटाता है"}),
            Mk("Database Design","Which statement about an index is correct?","Index के बारे में कौन-सा कथन सही है?",
                new[]{"It speeds up searches (reads) but can slow down writes","It always speeds up inserts","It reduces a table's size to zero","It is required on every column"},0,null,
                new[]{"यह searches (reads) तेज़ करता है, पर writes धीमे कर सकता है","यह inserts को हमेशा तेज़ करता है","यह table का size शून्य कर देता है","यह हर column पर ज़रूरी है"}),
        };

        // ---------------- Logical reasoning (10) ----------------
        static readonly Q[] Logic = {
            Mk("Numerical Reasoning","Complete the series: 2, 4, 8, 16, ?","Series पूरी करें: 2, 4, 8, 16, ?",new[]{"24","30","32","64"},2),
            Mk("Numerical Reasoning","Complete the series: 5, 10, 15, 20, ?","Series पूरी करें: 5, 10, 15, 20, ?",new[]{"22","25","30","35"},1),
            Mk("Logical Reasoning","If 5 machines make 5 items in 5 minutes, how long will 100 machines take to make 100 items?","यदि 5 machines 5 मिनट में 5 items बनाती हैं, तो 100 machines को 100 items बनाने में कितना समय लगेगा?",
                new[]{"100 minutes","20 minutes","5 minutes","1 minute"},2,null,new[]{"100 मिनट","20 मिनट","5 मिनट","1 मिनट"}),
            Mk("Logical Reasoning","A is taller than B. B is taller than C. Who is the shortest?","A, B से लंबा है। B, C से लंबा है। सबसे छोटा कौन है?",
                new[]{"A","B","C","Cannot say"},2,null,new[]{"A","B","C","कह नहीं सकते"}),
            Mk("Logical Reasoning","Find the odd one out.","बेमेल (odd one out) चुनें।",new[]{"Java","C#","Python","MySQL"},3),
            Mk("Numerical Reasoning","What is 25% of 240?","240 का 25% कितना होता है?",new[]{"50","60","70","80"},1),
            Mk("Numerical Reasoning","A train travels 120 km in 2 hours. What is its speed?","एक ट्रेन 2 घंटे में 120 किमी चलती है। उसकी चाल क्या है?",
                new[]{"50 km/h","60 km/h","70 km/h","80 km/h"},1,null,new[]{"50 किमी/घंटा","60 किमी/घंटा","70 किमी/घंटा","80 किमी/घंटा"}),
            Mk("Logical Reasoning","If today is Wednesday, what day will it be after 10 days?","यदि आज बुधवार है, तो 10 दिन बाद कौन-सा दिन होगा?",
                new[]{"Friday","Saturday","Sunday","Monday"},1,null,new[]{"शुक्रवार","शनिवार","रविवार","सोमवार"}),
            Mk("Numerical Reasoning","What is the decimal value of the binary number 1010?","Binary संख्या 1010 का decimal मान क्या है?",new[]{"8","10","12","14"},1),
            Mk("Numerical Reasoning","How many bits are there in 1 byte?","1 byte में कितने bits होते हैं?",new[]{"4","8","16","32"},1),
        };

        static void AddMcq(AppDb db, int sid, Q[] qs, bool hi)
        {
            for (int i = 0; i < qs.Length; i++)
            {
                var q = qs[i]; var o = hi && q.OHi != null ? q.OHi : q.O; var pts = new[] { 0, 0, 0, 0 }; pts[q.Ok] = 1;
                var text = (hi ? q.Hi : q.En) + (q.Code == null ? "" : "\n```\n" + q.Code.Trim() + "\n```");
                db.Questions.Add(new Question { SectionId = sid, Order = i + 1, Kind = "mcq", Competency = q.C, Text = text, A = o[0], B = o[1], C = o[2], D = o[3], Points = string.Join(",", pts) });
            }
        }

        static void Build(AppDb db, bool hi)
        {
            var a = new Assessment
            {
                Name = hi ? "Java & .NET Technical Assessment - Hindi" : "Java & .NET Technical Assessment - English", Key = Svc.NewKey(), Language = hi ? "hi" : "en", BufferMin = 5, Folder = "IT",
                Instructions = hi ? "कृपया सभी sections एक ही बैठक में पूरे करें। आपके उत्तर अपने-आप save होते हैं।" : "Please complete all sections in one sitting. Your answers are saved automatically."
            };
            db.Assessments.Add(a); db.SaveChanges();
            string mcqIntro = hi ? "इस section में बहुविकल्पीय प्रश्न हैं। प्रत्येक प्रश्न का सही उत्तर चुनें। हर प्रश्न का केवल एक सही उत्तर है। Code काले box में दिखाया जाता है।"
                                 : "This section has multiple-choice questions. Choose the best answer for each question. Each question has exactly one correct answer. Code is shown in a dark box.";
            Section S(int order, string name, int min, string kind, string intro) { var s = new Section { AssessmentId = a.Id, Order = order, Name = name, Minutes = min, Kind = kind, Intro = intro }; db.Sections.Add(s); db.SaveChanges(); return s; }
            var sj = S(1, "Core Java", 20, "mcq", mcqIntro);
            var sn = S(2, "C# and .NET", 20, "mcq", mcqIntro);
            var ss = S(3, "SQL and Databases", 15, "mcq", mcqIntro);
            var sl = S(4, "Logical Reasoning", 15, "mcq", mcqIntro);
            var sp = S(5, "Work Style", 15, "pair", hi
                ? "इस section में कार्यस्थल के व्यवहार से जुड़े कथनों के जोड़े दिए गए हैं। हर जोड़े में चुनें कि कौन-सा कथन आप पर ज़्यादा लागू होता है और कितना। कोई उत्तर सही या गलत नहीं है, इसलिए ईमानदारी से उत्तर दें।"
                : "This section has pairs of statements about work behaviour. For each pair, choose the statement that describes you better and how strongly. There are no right or wrong answers, so answer honestly.");
            AddMcq(db, sj.Id, Java, hi); AddMcq(db, sn.Id, Net, hi); AddMcq(db, ss.Id, Sql, hi); AddMcq(db, sl.Id, Logic, hi);
            for (int i = 0; i < PairComp.Length; i++)
            {
                var p = hi ? PairsHi[i] : null; string pos = hi ? p![1] : PairsEn[i][0], neg = hi ? p![2] : PairsEn[i][1];
                bool posRight = i % 2 == 0;
                db.Questions.Add(new Question { SectionId = sp.Id, Order = i + 1, Kind = "pair", Competency = PairComp[i],
                    Text = hi ? "अपने लिए सबसे अधिक लागू होने वाला विकल्प चुनें।" : "Choose the option that applies to you the most.",
                    A = posRight ? neg : pos, B = posRight ? pos : neg, Reverse = !posRight });
            }
            db.SaveChanges();
        }

        public static void Run(AppDb db, IConfiguration cfg)
        {
            if (!db.Users.Any())
            {
                var u = new AppUser { Name = "Admin", Email = cfg["AdminEmail"]!.ToLower(), Role = "Admin" };
                u.PasswordHash = Auth.H.HashPassword(u, cfg["AdminPassword"]!);
                db.Users.Add(u); db.SaveChanges();
            }
            if (db.Assessments.Any()) return;
            Build(db, false); Build(db, true);
        }
    }
}
