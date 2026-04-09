using System.Data.Common;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

do{
  Console.WriteLine("1) Display All Blogs");
  Console.WriteLine("2) Add Blog");
  Console.WriteLine("3) Create Post");
  Console.WriteLine("4) Display Posts");
  Console.WriteLine("Enter to quit");
  string? choice = Console.ReadLine();
  logger.Info("User choice: {Choice}", choice);

  var db = new DataContext();

  if (choice == "1")
  {
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);
    int blogCount = db.Blogs.Count();
    Console.WriteLine(blogCount+" blogs returned:");
    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
  }
  else if (choice == "2")
  {
    var query = db.Blogs.OrderBy(b => b.Name);
    // Create and save a new Blog
    Console.WriteLine("Enter a name for a new Blog: ");
    string? name = Console.ReadLine();
    if (string.IsNullOrEmpty(name)||db.Blogs.Any(c => c.Name == name))
    {
      if (string.IsNullOrEmpty(name)){logger.Error("Name can not be blank.");}
      if (db.Blogs.Any(c => c.Name == name)){logger.Error("This blog already exists!");}
    }
    else {
      var blog = new Blog { Name = name };
      db.AddBlog(blog);
      logger.Info("Blog added - {name}", name); 
    }
  }
  else if (choice == "3")
  {
    //blog selection
    Console.WriteLine("Select the blog you'd like to post to:");
    foreach (var item in db.Blogs)
    {
      Console.WriteLine(item.BlogId+") "+item.Name);
    }
    string? blogId = Console.ReadLine();
    if (string.IsNullOrEmpty(blogId)){logger.Error("Blog Id is blank!");}
    else if (db.Blogs.Any(b => b.BlogId == int.Parse(blogId)))
    {
      logger.Info("Blog chosen: (Blog {BlogId})", blogId);
      // continue post creation
      Console.WriteLine("Enter post title.");
      string? title = Console.ReadLine();
      if(string.IsNullOrEmpty(title)){logger.Error("Title can not be blank.");}
      else
      {
        Console.WriteLine("Enter post content.");
        string? content = Console.ReadLine();
        if(string.IsNullOrEmpty(content)){logger.Error("Content can not be blank.");}
        else
        {
          var post = new Post{Title=title, Content=content, BlogId=int.Parse(blogId)};
          db.AddPost(post);
          logger.Info("Post added to {blogName} - {title}", db.Blogs.Single(b => b.BlogId == int.Parse(blogId)).Name, title); 
        }
      }
      
    }
    else
    {
      logger.Error("There is not a blog with this Id.");
    }
  }
  else if (choice == "4")
  {
    //blog selection -- add "all" option
    Console.WriteLine("Select the blog you'd like to view:");
    Console.WriteLine("0) All Blogs");
    foreach (var item in db.Blogs)
    {
      Console.WriteLine(item.BlogId+") "+item.Name);
    }
    string? blogId = Console.ReadLine();
    if (string.IsNullOrEmpty(blogId)){logger.Error("Blog Id is blank!");}
    else if (blogId == "0")
    {
      logger.Info("Blog chosen: All");
      //display every post
      int postCount = db.Posts.Count();
      Console.WriteLine(postCount+" posts returned:");
      foreach(var obj in db.Posts.Join(db.Blogs, Posts => Posts.BlogId, Blogs => Blogs.BlogId, 
      (Posts, Blogs) => new { Title = Posts.Title, BlogName = Blogs.Name, Content = Posts.Content})){
        Console.WriteLine(obj.Title +" - "+ obj.BlogName);
        Console.WriteLine(obj.Content);
      }
    }
    else if (db.Blogs.Any(b => b.BlogId == int.Parse(blogId)))
    {
      logger.Info("Blog chosen: (Blog {BlogId})", blogId);
      // continue post display
      int postCount = db.Posts.Where(b => b.BlogId == int.Parse(blogId)).Count();
      Console.WriteLine(postCount+" posts returned:");
      foreach(var obj in db.Posts.Join(db.Blogs, Posts => Posts.BlogId, Blogs => Blogs.BlogId, 
      (Posts, Blogs) => new { Title = Posts.Title, BlogName = Blogs.Name, Content = Posts.Content, BlogId = Blogs.BlogId}).Where(b => b.BlogId == int.Parse(blogId))){
        Console.WriteLine(obj.Title +" - "+ obj.BlogName);
        Console.WriteLine(obj.Content);
      }
    }
    else
    {
      logger.Error("There is not a blog with this Id.");
    }
  }
  else if (string.IsNullOrEmpty(choice)) {
      break;
    } 
  else {
    logger.Info("Invalid choice");
  }
} while (true);

logger.Info("Program ended");