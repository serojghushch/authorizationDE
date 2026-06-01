using authorizationDE.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace authorizationDE
{
    public partial class kaptcha: Form
    {
        public kaptcha()
        {
            InitializeComponent();
        }
        private List<int> pictures = new List<int>() { 3, 4, 1, 2 };
        private Model1 db = new Model1();

    }
}
