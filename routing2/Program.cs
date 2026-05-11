using Microsoft.AspNetCore.Mvc.Routing;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace routing2
{


    
    internal class Post 
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }

        public string Slug { get; set; }

        public string postImage { get; set; }
        public List<Category> Categories { get; set; }
    }
    internal class Category 
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Program
    {
         static List<Post> posts = new List<Post>();
        static List<Category> categories = new List<Category>();

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddRazorPages();

            var app = builder.Build();

            string ReturnHTML(Post post)
            {
                var html = $@"<html>
<head>
   <link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <div class='post'>
        <h2>{post.Title}</h2>
        <img src='{post.postImage}' alt='{post.Title}' />
        <p>{post.Content}</p>
        <ul>
";
                foreach (var category in post.Categories)
                {
                    html += $"<li>{category.Name}</li>";
                }
                html += @"
        </ul>
    </div>
</body>
</html>";
                return html;
            }
            string ErrorsHTML(List<string> errors, string backUrl)
            {
                string html = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Errors</title>
    <link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <div class='message error'>
        <h1>Errors</h1>
        <ul class='error-list'>
";

                foreach (var error in errors)
                {
                    html += $"<li>{error}</li>";
                }

                html += $@"
        </ul>
        <a href='{backUrl}'>Go back</a>
    </div>
</body>
</html>";

                return html;
            }


            string RenderPostCard(List<Post> posts)
            {
                var html = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Posts</title>
    <link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Posts</h1>
    <div class='container'>
";

                foreach (var post in posts)
                {
                    html += $@"
        <div class='post'>
            <h2>{post.Title}</h2>
            <img src='{post.postImage}' alt='{post.Title}' />
            <p>{post.Content}</p>
            <ul>";

                    foreach (var category in post.Categories)
                    {
                        html += $"<li>{category.Name}</li>";
                    }

                    html += $@"
            </ul>
            <a href='/posts/{post.Id}'>Read more</a>
            <a href='/postedit/{post.Id}'>Edit</a>
        </div>";
                }

                html += @"
    </div>
</body>
</html>";

                return html;
            }


            string MessageHtml(string title, string message, string linkText = "Back", string linkUrl = "/", string type = "message")
            {
                return $@"
<html>
<head>
<meta charset='utf-8'>
<link rel='stylesheet' href='/css/site.css'/>

</head>
<body>
    <div class='{type}'>
        <h1>{title}</h1>
        <p>{message}</p>
        <a href='{linkUrl}' class='button'>{linkText}</a>
    </div>
</body>
</html>
";
            }





            app.MapGet("/home", async context => { 
                  
                      await context.Response.WriteAsync("Welcome to the Home page!");
                  });
            
              app.MapGet("/posts", async context => {

                  if (!posts.Any()) { 
                  
                      await context.Response.WriteAsync(MessageHtml("No Posts", "No posts available.", "Add Post", "/addpost"));
                      return;
                  }
 

                  context.Response.ContentType = "text/html; charset=utf-8";
                  await context.Response.WriteAsync(RenderPostCard(posts));
              });

            app.MapGet("/posts/{id:int}", (int id) => {

                var post = posts.FirstOrDefault(p => p.Id == id);
                if (post == null)
                {
                    return Results.NotFound($"Post with id {id} not found.");
                }


                return Results.Content(ReturnHTML(post), "text/html; charset=utf-8");


            });

            app.MapGet("/posts/{slug}", (string slug) => { 
            
                var post = posts.FirstOrDefault(p => p.Slug == slug);
                if (post == null)
                {
                    return Results.NotFound($"Post with slug '{slug}' not found.");
                }
             


                return Results.Content(ReturnHTML(post), "text/html; charset=utf-8");
            });
           
            app.MapGet("/posts/categoryname/{sortByCategoryName}", async (HttpContext context, string sortByCategoryName) =>
            {
            var postsByCategory = posts.Where(p => p.Categories.Any(c => c.Name.Equals(sortByCategoryName, StringComparison.OrdinalIgnoreCase))).ToList();
            if (!postsByCategory.Any())
            {
                 context.Response.StatusCode = 404;
                 await context.Response.WriteAsync(MessageHtml("No Posts", $"No posts found for category '{sortByCategoryName}'.", "Back", "/categories", "error"));
                 return;
            }
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync(RenderPostCard(postsByCategory));
            });



            app.MapGet("/categories", async context =>
            {
                if (!categories.Any())
                {
                    await context.Response.WriteAsync(MessageHtml("No Categories", "No categories available.", "Back", "/", "error"));
                    return;
                }
                string html = $@"


<html>

<head>
<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Categories</h1>
    <div class='container'>
";
                foreach (var category in categories)
                {
                    html += $@"
        <div class='category'>
            <h2>{category.Name}</h2>
        </div>

";

                }

                html += @"   </div>
</body>
</html>
";
                await context.Response.WriteAsync(html);

            });
           
            app.MapGet("/categories/{categoryName}", (string categoryName) => {
                var filteredPosts = posts.Where(p => p.Categories.Any(c => c.Name == categoryName)).ToList();
                if (!filteredPosts.Any())
                {
                    return Results.Content(MessageHtml("No Posts", $"No posts found for category '{categoryName}'.", "Back", "/categories", "error"), "text/html; charset=utf-8");
                }
                string html = $@"


<html>
<head>
<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Click on the link</h1>
    <div class='container'>
";
                foreach (var post in filteredPosts)
                {
                    html += $@"<a href='/posts/{post.Id}'>{post.Title}</a>
";
                }
                return Results.Content(html, "text/html; charset=utf-8");


            });
            app.MapGet("/addpost", () =>
            {
                string html = @"
<html>
<head>

<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Add a new Post</h1>

    <form method='post' action='/addpost'>
        <input name='title' placeholder='Title' />
        <textarea name='content' placeholder='Content'></textarea>
        <input name='slug' placeholder='Slug' />
        <input name='postImage' placeholder='Image URL' />
        <input name='categories' placeholder='cat1, cat2' />
        <button type='submit'>Add</button>
    </form>
</body>
</html>";

                return Results.Content(html, "text/html; charset=utf-8");
            });

            app.MapPost("/addpost", async (HttpContext context) =>
            {
                var form = await context.Request.ReadFormAsync();

                var title = form["title"].ToString();
                var content = form["content"].ToString();
                var slug = form["slug"].ToString();
                var postImage = form["postImage"].ToString();
                var categoriesInput = form["categories"].ToString();

                var errors = new List<string>();

                if (string.IsNullOrWhiteSpace(title))
                    errors.Add("Title is required.");

                if (string.IsNullOrWhiteSpace(content))
                    errors.Add("Content is required.");

                if (string.IsNullOrWhiteSpace(slug))
                    errors.Add("Slug is required.");

                if (string.IsNullOrWhiteSpace(postImage))
                    errors.Add("Image URL is required.");

                if (string.IsNullOrWhiteSpace(categoriesInput))
                    errors.Add("At least one category is required.");
                if (errors.Any())
                {
                    return Results.Content(
                        ErrorsHTML(errors, "/addpost"),
                        "text/html; charset=utf-8"
                    );
                }

                if (posts.Any(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase)))
                {
                    return Results.Content(MessageHtml("Error", "Slug already exists.", "Go back", "/addpost", "error"), "text/html; charset=utf-8");
                }

                var categoryNames = categoriesInput
                    .Split(',')
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .ToList();

                var postCategories = new List<Category>();

                foreach (var categoryName in categoryNames)
                {
                    var category = categories.FirstOrDefault(c =>
                        c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

                    if (category == null)
                    {
                        category = new Category
                        {
                            Id = categories.Count + 1,
                            Name = categoryName
                        };

                        categories.Add(category);
                    }

                    postCategories.Add(category);
                }

                var newPost = new Post
                {
                    Id = posts.Count + 1,
                    Title = title,
                    Content = content,
                    Slug = slug,
                    postImage = postImage,
                    Categories = postCategories
                };

                posts.Add(newPost);

                return Results.Redirect($"/posts/{newPost.Id}");
            });
            app.MapGet("/addcategory", () =>
            {
                string html = @"
<html>
<head>
<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Add a new Category</h1>
    <form method='post' action='/addcategory'>
        <input name='name' placeholder='Category Name' />
        <button type='submit'>Add</button>
    </form>
</body>
</html>";


                return Results.Content(html, "text/html");
            });
            app.MapPost("/addcategory", async context => 
            {
                var form = await context.Request.ReadFormAsync();
                var name = form["name"];
                if (string.IsNullOrWhiteSpace(name))
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Category name is required.", "Go back", "/addcategory", "error"));
                    return;
                }
                if (categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Category already exists.", "Go back", "/addcategory", "error"));
                    return;
                }
                var newCategory = new Category { Id = categories.Count + 1, Name = name };
                categories.Add(newCategory);
                await context.Response.WriteAsync(MessageHtml("Success", $"Category '{name}' added successfully.", "View Categories", "/categories", "success"));
            });
            app.MapGet("/categoriesedit", () =>
            {
                string html = @"
<html>
<head>

<link rel='stylesheet' href='/css/site.css' />

</head>
<body>
<h1>Edit Categories</h1>
<div class='container'>
";

                foreach (var category in categories)
                {
                    html += $@"
        <div class='category'>
            <h2>{category.Name}</h2>
            <form method='post' action='/categoryedit'>
                <input name='name' value='{category.Name}' />
                <input type='hidden' name='id' value='{category.Id}' />
                <button class='button' type='submit'>Edit</button>
            </form>
        </div>
";
                }

                html += @"
</div>
</body>
</html>";

                return Results.Content(html, "text/html");
            });
            app.MapPost("/categoryedit", async context => 
            {

                var form = await context.Request.ReadFormAsync() ;
                int id = int.Parse(form["id"]);
                var categoryName = form["name"];
                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                      await context.Response.WriteAsync(MessageHtml("Error", "Category name is required.", "Go back", "/categoriesedit", "error"));
                        return;

                    }
                    var nameExists = categories.Any(c => c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase) && c.Id != id);
                if (nameExists)
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Category name already exists.", "Go back", "/categoriesedit", "error"));
                    return;
                }
                var category = categories.FirstOrDefault(c => c.Id == id);
                if (category == null)
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Category not found.", "Go back", "/categoriesedit", "error"));
                    return;
                }
                category.Name = categoryName;
                await context.Response.WriteAsync(MessageHtml("Success", $"Category '{categoryName}' updated successfully.", "View Categories", "/categories", "success"));


            });
            app.MapGet("/postedit/{id:int}", (int id) => {
                var post = posts.FirstOrDefault(p => p.Id ==id);
                if (post == null)
                {
                    return Results.NotFound($"Post with id {id} not found.");
                }

                string categoriesString = string.Join(", ", post.Categories.Select(c => c.Name));
                string html = $@"
<html>
<head>
<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Edit Post</h1>
    <form method='post' action='/postEdit'>
        <input name='id' type='hidden' value='{post.Id}' />
        <input name='title' placeholder='Title' value='{post.Title}' />
        <textarea name='content'>{post.Content}</textarea>
        <input name='slug' placeholder='Slug' value='{post.Slug}' />
        <input name='postImage' placeholder='Image URL' value='{post.postImage}' />
        <input name='categories' placeholder='cat1, cat2' value='{categoriesString}' />
        <button type='submit'>Save</button>
    </form>
</body>
</html>";
                return Results.Content(html, "text/html");
                



            });
            app.MapPost("/postedit", async context =>
            {
                var form = await context.Request.ReadFormAsync();

                int id = int.Parse(form["id"]);



                var post = posts.FirstOrDefault(p => p.Id == id);
                if (post == null)
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Post not found.", "View Posts", "/posts", "error"));
                    return;
                }


                    var title = form["title"];
                var content = form["content"];
                var slug = form["slug"];
                var postImage = form["postImage"];

                var categoryNames = form["categories"]
                    .ToString()
                    .Split(',')
                    .Select(c => c.Trim())
                    .ToList();

                var postCategories = new List<Category>();

                foreach (var name in categoryNames)
                {
                    var category = categories.FirstOrDefault(c =>
                        c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                    if (category == null)
                    {
                        category = new Category
                        {
                            Id = categories.Count + 1,
                            Name = name
                        };

                        categories.Add(category);
                    }

                    postCategories.Add(category);
                }

               
                post.Title = title;
                post.Content = content;
                post.Slug = slug;
                post.postImage = postImage;
                post.Categories = postCategories;

                await context.Response.WriteAsync(MessageHtml("Success", $"Post '{title}' updated successfully.", "View Post", $"/posts/{post.Id}", "success"));
            });
            app.MapGet("/poststodelete", async context =>
            {
                if (!posts.Any())
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "No posts available.", "View Posts", "/posts", "error"));
                    return;
                }

                string html = @"

<html>
<head>
<link rel='stylesheet' href='/css/site.css' />

</head>
<body>
    <h1>Posts</h1>
    <div class='container'>
";
                foreach (var post in posts)
                {
                    html += $@"
        <div class='post'>
            <h2>{post.Title}</h2>
            <img src='{post.postImage}' alt='{post.Title}' />
            <p>{post.Content}</p>
            <form method='post' action='/deletePost'>
                <input type='hidden' name='id' value='{post.Id}' />
                <button type='submit'>Delete</button>
            </form>
        </div>

            


";
                    }
                html += @"
    </div>
</body>
</html>";
                await context.Response.WriteAsync(html);

            });
            app.MapPost("/deletepost", async context =>
            {
                var form = await context.Request.ReadFormAsync();
                int id = int.Parse(form["id"]);
                var post = posts.FirstOrDefault(p => p.Id == id);
                if (post != null)
                {
                    posts.Remove(post);
                    await context.Response.WriteAsync(MessageHtml("Success", $"Post '{post.Title}' deleted successfully.", "View Posts", "/poststodelete", "success"));
                }
                else
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Post not found.", "View Posts", "/poststodelete", "error"));
                }
            });
            app.MapGet("/categoriestodelete", async context =>
            {
                if (!categories.Any())
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "No categories available.", "View Categories", "/categoriestodelete", "error"));
                    return;
                }

                string html = @"
<html>
<head>
<link rel='stylesheet' href='/css/site.css' />
</head>
<body>
    <h1>Categories</h1>
    <div class='container'>
";
                foreach (var category in categories)
                {
                    html += $@"
        <div class='category'>
            <h2>{category.Name}</h2>
            <form method='post' action='/deleteCategory'>
                <input type='hidden' name='id' value='{category.Id}' />
                <button type='submit'>Delete</button>
            </form>
        </div>

";
                }
                html += @"
    </div>
</body>
</html>";
                await context.Response.WriteAsync(html);
                });
            app.MapPost("/deletecategory", async context =>
            {
                var form = await context.Request.ReadFormAsync();
                int id = int.Parse(form["id"]);
                var category = categories.FirstOrDefault(c => c.Id == id);
                if (category != null)
                {
                   
                    foreach (var post in posts)
                    {
                        post.Categories.RemoveAll(c => c.Id == id);
                    }
                    categories.Remove(category);
                    await context.Response.WriteAsync(MessageHtml("Success", $"Category '{category.Name}' deleted successfully.", "View Categories", "/categoriestodelete", "success"));
                }
                else
                {
                    await context.Response.WriteAsync(MessageHtml("Error", "Category not found.", "View Categories", "/categoriestodelete", "error"));
                }
            });
            app.MapGet("/search/urlquery", (string search) => {
                var matchingPosts = posts.Where(p => p.Title.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Content.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
                if (!matchingPosts.Any())
                {
                    return Results.NotFound($"No posts found matching '{search}'.");
                }


                return Results.Content(RenderPostCard(matchingPosts), "text/html; charset=utf-8");


            }   );



            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
