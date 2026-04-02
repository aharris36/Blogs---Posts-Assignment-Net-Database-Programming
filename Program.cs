using System.Data.Common;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

do{
  Console.WriteLine("1- Display All Blogs");
  Console.WriteLine("2- Add Blog");
  Console.WriteLine("3- Create Post");
  Console.WriteLine("4- Display Posts");
  Console.WriteLine("Enter to quit");
  string? choice = Console.ReadLine();
  logger.Info("User choice: {Choice}", choice);

  var db = new DataContext();

  if (choice == "1")
  {
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);

    Console.WriteLine("All blogs in the database:");
    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
  }
  else if (choice == "2")
  {
    // Create and save a new Blog
    Console.Write("Enter a name for a new Blog: ");
    var name = Console.ReadLine();
    while (string.IsNullOrEmpty(name))
    {
      logger.Error("Name can not be blank.");
      Console.Write("Enter a name for a new Blog: ");
      name = Console.ReadLine();
    }
    var blog = new Blog { Name = name };

    db.AddBlog(blog);
    logger.Info("Blog added - {name}", name);

  }
  else if (choice == "3")
  {
    //blog selection

    //get post details and then create post

  }
  else if (choice == "4")
  {
    //blog selection -- add "all" option

    //display all info for each post under the blog. also count number of posts

  }
  else if (string.IsNullOrEmpty(choice)) {
      break;
    } 
  else {
    logger.Info("Invalid choice");
  }
} while (true);

logger.Info("Program ended");