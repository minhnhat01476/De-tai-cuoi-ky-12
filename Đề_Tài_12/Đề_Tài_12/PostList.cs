using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Đề_Tài_12
{
    public class Node
    {
        public Post Data;
        public Node Link;
        public Node(Post data) 
        { 
            this.Data = data; 
            this.Link = null; 
        }
    }

    public class PostList
    {
        public Node Head;
        public void AddFirst(Post newPost)
        {
            Node newNode = new Node(newPost);
            newNode.Link = this.Head;
            this.Head = newNode;
        }
        public bool DeletePost(string id)
        {
            if (this.Head == null) return false;
            if (this.Head.Data.ID == id)
            {
                this.Head = this.Head.Link;
                return true;
            }
            Node current = this.Head;
            while (current.Link != null && current.Link.Data.ID != id)
            {
                current = current.Link;
            }
            if (current.Link != null)
            {
                current.Link = current.Link.Link;
                return true;
            }
            return false;
        }
        public bool UpdatePost(string id, string newContent)
        {
            Node current = this.Head;
            while (current != null)
            {
                if (current.Data.ID == id)
                {
                    current.Data.Content = newContent;
                    return true;
                }
                current = current.Link;
            }
            return false;
        }
        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                Node current = this.Head;
                while (current != null)
                {
                    writer.WriteLine($"{current.Data.ID}|{current.Data.Content}|{current.Data.PostTime}|{current.Data.Likes}");
                    current = current.Link;
                }
            }
        }
        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return;

            this.Head = null;

            string[] lines = File.ReadAllLines(filePath);

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length == 4)
                {
                    Post loadedPost = new Post(parts[0], parts[1]);
                    loadedPost.PostTime = DateTime.Parse(parts[2]);
                    loadedPost.Likes = int.Parse(parts[3]);

                    this.AddFirst(loadedPost);
                }
            }
        }
        public List<Post> SearchPosts(string keyword)
        {
            List<Post> results = new List<Post>();
            if (this.Head == null || string.IsNullOrWhiteSpace(keyword))
            {
                return results;
            }

            Node current = this.Head;
            string lowerKeyword = keyword.ToLower();

            while (current != null)
            {
                if (current.Data.Content.ToLower().Contains(lowerKeyword) ||
                    current.Data.ID.ToLower().Contains(lowerKeyword))
                {
                    results.Add(current.Data);
                }
                current = current.Link;
            }

            return results;
        }
    }
}
