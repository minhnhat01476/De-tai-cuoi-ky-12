using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Đề_Tài_12
{
    public partial class Form1 : Form
    {
        PostList postList = new PostList();
        string dataFilePath = "DataBaiDang.txt";

        public Form1()
        {
            InitializeComponent();
        }
        void Duyetdanhsach()
        {
            listBox1.Items.Clear();
            Node current = postList.Head;
            while (current != null)
            {
                listBox1.Items.Add($"{current.Data.ID} - {current.Data.Content} ({current.Data.PostTime.ToString("HH:mm")})");
                current = current.Link;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) || string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ ID và Nội dung!");
                return;
            }

            Post newPost = new Post(txtID.Text, txtContent.Text);
            postList.AddFirst(newPost);

            txtID.Clear(); txtContent.Clear();
            Duyetdanhsach();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            bool isDeleted = postList.DeletePost(txtID.Text);
            if (isDeleted)
                MessageBox.Show("Xóa thành công!");
            else
                MessageBox.Show("Không tìm thấy ID bài đăng!");

            Duyetdanhsach();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            bool isUpdated = postList.UpdatePost(txtID.Text, txtContent.Text);
            if (isUpdated)
                MessageBox.Show("Cập nhật thành công!");
            else
                MessageBox.Show("Không tìm thấy ID bài đăng!");

            Duyetdanhsach();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            postList.SaveToFile(dataFilePath);
            MessageBox.Show("Đã lưu dữ liệu xuống file!");
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            postList.LoadFromFile(dataFilePath);
            Duyetdanhsach();
            MessageBox.Show("Đã tải dữ liệu từ file!");
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm!");
                return;
            }

            List<Post> searchResults = postList.SearchPosts(keyword);

            listBox1.Items.Clear();

            if (searchResults.Count == 0)
            {
                listBox1.Items.Add("Không tìm thấy kết quả nào phù hợp.");
            }
            else
            {
                foreach (Post p in searchResults)
                {
                    listBox1.Items.Add($"{p.ID} - {p.Content} ({p.PostTime.ToString("HH:mm")})");
                }
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            Duyetdanhsach();
        }
        //name error do chưa có UI để đặt theo nên name mặc định
    }
}
