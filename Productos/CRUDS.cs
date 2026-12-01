/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 01/12/2026
 * Hora: 07:33 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of CRUDS.
	/// </summary>
	public partial class CRUDS : Form
	{
		public CRUDS()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnProductosClick(object sender, EventArgs e)
		{
			PRODUCTOS p = new PRODUCTOS();
			p.Show();
			this.Hide();
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void RegresarToolStripMenuItemClick(object sender, EventArgs e)
		{
			frmLOGIN f = new frmLOGIN();
			f.Show();
			this.Hide();
		}
	}
}
