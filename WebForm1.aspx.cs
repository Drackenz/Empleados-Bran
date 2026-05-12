using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empleados_Bran
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        OleDbConnection conexion = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\branz\source\repos\Empleados-Bran\Empleados-Bran\EmpleadosBD-Bran.accdb");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            conexion.Open();

            string guardar = "insert into Empleados(Nombre,Cargo,Salario,Edad,Telefono) values('"+ TextBox2.Text + "','"+ TextBox3.Text + "','"+ TextBox4.Text + "','"+ TextBox5.Text + "','"+ TextBox6.Text + "')";
            OleDbDataAdapter da = new OleDbDataAdapter(guardar, conexion);
            DataSet ds = new DataSet();
            da.Fill(ds);
            conexion.Close();
            ScriptManager.RegisterStartupScript(this, GetType(), "mensaje", "alert('Datos guardados');", true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {

            OleDbDataAdapter da = new OleDbDataAdapter("update Empleados set Nombre='" + TextBox2.Text + "',Cargo='" + TextBox3.Text + "',Salario='" + TextBox4.Text + "',Edad='" + TextBox5.Text + "',Telefono='" + TextBox6.Text + "' where ID_Empleado=" + TextBox1.Text + "", conexion);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Empleado actualizado')", true);

        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("delete from Empleados where ID_Empleado=" + TextBox1.Text + "", conexion);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Empleado eliminado')", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Empleados", conexion);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button6_Click(object sender, EventArgs e)
        {

            bool temp = false;

            conexion.Open();
            OleDbCommand cmd = new OleDbCommand("select * from Empleados where ID_Empleado=" + TextBox1.Text + "", conexion);
            OleDbDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TextBox2.Text = dr.GetString(1);
                TextBox3.Text = dr.GetString(2);
                TextBox4.Text = dr.GetValue(3).ToString();
                TextBox5.Text = dr.GetValue(4).ToString();
                TextBox6.Text = dr.GetString(5);

                temp = true;
            }

            if (temp == false)
                Label1.Text = "Empleado no encontrado";

            conexion.Close();

        }
    }
}