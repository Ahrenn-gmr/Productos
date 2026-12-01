/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 01/12/2026
 * Hora: 07:33 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class frmLOGIN : Form
	{
		public frmLOGIN()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIniciarSesionClick(object sender, EventArgs e)
		{
			string usuario, contrasena;
			usuario = "cbtis";
			contrasena = "cbtis";
			if(txtUsuario.Text == usuario && txtContrasena.Text == contrasena)
			{
				CRUDS Pantalla2 = new CRUDS();
				Pantalla2.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("Los datos introducidos NO son correctos. Intente con datos validos de Inicio de Sesion", "Error de Validacion de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtUsuario.Text = "";
				txtContrasena.Text = "";
				txtUsuario.Focus();
				
			}
		}
	}
}
