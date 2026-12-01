/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 01/12/2026
 * Hora: 07:34 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Productos
{
	/// <summary>
	/// Description of AGREGAR.
	/// </summary>
	public partial class AGREGAR : Form
	{
		public string ClaveProducto {get; set;}
		public string NombreProducto { get; set; }
		public decimal PrecioProducto { get; set; }
		public int StockProducto { get; set; }
		
		public AGREGAR()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnVolverClick(object sender, EventArgs e)
		{
			PRODUCTOS productospantalla = new PRODUCTOS();
			productospantalla.Show();
			this.Hide;
		}
		
		void BtnGuardarCambiosClick(object sender, EventArgs e)
		{
			try
			{
				// Capturamos los datos de los 4 campos 
				ClaveProducto = txtClave.Text; 
				NombreProducto = txtNombreProducto.Text; 
				PrecioProducto = Convert.ToDecimal(txtPrecio.Text);
				StockProducto = Convert.ToInt32(txtStock.Text); 
				//Indicamos éxito y cerramos 
				this.DialogResult = DialogResult.OK;
				this.Close();
			} 
			
			catch (FormatException)
			{
				MessageBox.Show("Por favor, introduce un precio y un stock válidos (números).", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error); 
			}
		}
	}
}
