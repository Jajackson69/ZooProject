using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoo_Bazaar
{
	public class ButtonManager
	{
		public Form myHomePage { get; set; }
		public ButtonManager()
		{
			myHomePage = new MainPage();
		}


		public void ButtonDesign(Form form, Panel pnlNav, Control button)
		{
			((MainPage)myHomePage).loadform(form);
			pnlNav.Height = button.Height;
			pnlNav.Top = button.Top;
			pnlNav.Left = button.Left;
			button.BackColor = Color.FromArgb(46, 51, 73);

		}
	}
}
