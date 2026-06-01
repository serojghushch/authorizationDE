using authorizationDE.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace authorizationDE
{
    public partial class Form1: Form
    {
        public static Users CurrentUser;
        public List<int> pictures = new List<int>() { 3, 4, 1, 2 };
        public Model1 db = new Model1();
        public Form1()
        {

            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var login = textBox1.Text;
            var password = textBox2.Text;
            CurrentUser = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (CurrentUser != null)
            {
                if (CurrentUser.Status == 1)
                {
                    panelCaptcha.Visible = true;

                }
                if (CurrentUser.Status == 2)
                {
                    MessageBox.Show("блокировка");
                }
                return;


            }
            else
            {
                CurrentUser = db.Users.FirstOrDefault(u => u.Login == login);
                if(CurrentUser != null)
                {
                    if (CurrentUser.Status == 2)
                    {
                        MessageBox.Show("вы заблокированны обратитесь к администратору");
                        return;
                    }
                    CurrentUser.loginBadTry += 1;
                    db.SaveChanges();
                    MessageBox.Show($"пароль ввели неправильно осталось{3 - CurrentUser.loginBadTry} попытки");
                    if (CurrentUser.loginBadTry == 3)
                    {
                        CurrentUser.Status = 2;
                        db.SaveChanges();
                        MessageBox.Show("вы превысили ввод пароля");
                        return;

                    }
                    
                }
                else
                {
                    MessageBox.Show("пользователь не найден");
                }
            }
        }

        public void LoadPictures()
        {
            pictureBox1.Image = Image.FromFile($@"Pictures\{pictures[0]}.png");
            pictureBox2.Image = Image.FromFile($@"Pictures\{pictures[1]}.png");
            pictureBox3.Image = Image.FromFile($@"Pictures\{pictures[2]}.png");
            pictureBox4.Image = Image.FromFile($@"Pictures\{pictures[3]}.png");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (pictures[0] == 1)
            {
                panelCaptcha.Visible = false;

                if (CurrentUser.RoleID==1)
                {
                    MessageBox.Show("админ");
                }
                if (CurrentUser.RoleID == 2)
                {
                    MessageBox.Show("юзер");
                }
                CurrentUser.loginBadTry = 0;
                db.SaveChanges();
                MessageBox.Show("вы успешно авторизовались!");
            }
            else
            {
                CurrentUser.loginBadTry += 1;
                db.SaveChanges();
                MessageBox.Show($"пароль ввели неправильно осталось{3 - CurrentUser.loginBadTry} попытки");
                if (CurrentUser.loginBadTry == 3)
                {
                    CurrentUser.Status = 2;
                    db.SaveChanges();
                    MessageBox.Show("Вы заблокированны обратитесь к админу");
                    panelCaptcha.Visible = false;
                }

            }
                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int first = pictures[0];
            pictures[0] = pictures[1];
            pictures[1] = pictures[2];
            pictures[2] = pictures[3];
            pictures[3] = first;
            LoadPictures();


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPictures();
        }
    }
}
