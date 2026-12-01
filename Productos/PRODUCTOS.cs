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
	/// Description of PRODUCTOS.
	/// </summary>
	public partial class PRODUCTOS : Form
	{
		public PRODUCTOS()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			// 1. Validar 
		    if (dataGridView1.SelectedRows.Count > 0)
		    {
		        // Preguntar 
		        DialogResult resultado = MessageBox.Show("¿Estás seguro de eliminar este producto?", 
		            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
		
		        if (resultado == DialogResult.Yes)
		        {
		            // Obtener la fila seleccionada y eliminarla 
		            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
		        }
		    }
		    else
		    {
		        MessageBox.Show("Por favor, selecciona una línea de la tabla para eliminar.", 
		            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
		    }
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			// Validar 
		    if (dataGridView1.SelectedRows.Count > 0)
		    {
		        // Extraemos los datos 
		        string clave = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
		        string nombre = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
		        decimal precio = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells[2].Value);
		        int stock = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[3].Value);
		
		        // Abrimos el formulario 
		        EDITAR frm = new EDITAR(clave, nombre, precio, stock);
		
		        if (frm.ShowDialog() == DialogResult.OK)
		        {
		            // Actualizamos 
		            dataGridView1.SelectedRows[0].Cells[0].Value = frm.ClaveActual;
		            dataGridView1.SelectedRows[0].Cells[1].Value = frm.NombreActual;
		            dataGridView1.SelectedRows[0].Cells[2].Value = frm.PrecioActual;
		            dataGridView1.SelectedRows[0].Cells[3].Value = frm.StockActual;
		        }
		    }
		    else
		    {
		        MessageBox.Show("Por favor, selecciona una línea de la tabla para editar.", 
		            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
		    }
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			FormAgregar frm = new FormAgregar();
    
		    if (frm.ShowDialog() == DialogResult.OK)
		    {
		        // Agregamos 
		        dataGridView1.Rows.Add(frm.ClaveProducto, frm.NombreProducto, frm.PrecioProducto, frm.StockProducto);
		    }
		}
	}
}
