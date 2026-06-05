using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace EscuelaCRUD
{
    public partial class Alumno : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection(
        ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargar();
            }
        }

        void cargar()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Alumno", cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Alumno VALUES(@Codigo,@PN,@SN,@PA,@SA,@Edad,@Direccion)", cn);

            cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
            cmd.Parameters.AddWithValue("@PN", txtPrimerNombre.Text);
            cmd.Parameters.AddWithValue("@SN", txtSegundoNombre.Text);
            cmd.Parameters.AddWithValue("@PA", txtPrimerApellido.Text);
            cmd.Parameters.AddWithValue("@SA", txtSegundoApellido.Text);
            cmd.Parameters.AddWithValue("@Edad", txtEdad.Text);
            cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);

            cmd.ExecuteNonQuery();

            cn.Close();

            cargar();
        }

        protected void GridView1_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            string codigo = GridView1.DataKeys[e.RowIndex].Value.ToString();

            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Alumno WHERE CodigoAlumno=@Codigo", cn);

            cmd.Parameters.AddWithValue("@Codigo", codigo);

            cmd.ExecuteNonQuery();

            cn.Close();

            cargar();
        }

        protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            cargar();
        }

        protected void GridView1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            cargar();
        }

        protected void GridView1_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            string codigo = GridView1.DataKeys[e.RowIndex].Value.ToString();

            GridViewRow row = GridView1.Rows[e.RowIndex];

            string pn = ((System.Web.UI.WebControls.TextBox)row.Cells[1].Controls[0]).Text;
            string sn = ((System.Web.UI.WebControls.TextBox)row.Cells[2].Controls[0]).Text;
            string pa = ((System.Web.UI.WebControls.TextBox)row.Cells[3].Controls[0]).Text;
            string sa = ((System.Web.UI.WebControls.TextBox)row.Cells[4].Controls[0]).Text;
            string edad = ((System.Web.UI.WebControls.TextBox)row.Cells[5].Controls[0]).Text;
            string direccion = ((System.Web.UI.WebControls.TextBox)row.Cells[6].Controls[0]).Text;

            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE Alumno SET PrimerNombre=@PN,SegundoNombre=@SN,PrimerApellido=@PA,SegundoApellido=@SA,Edad=@Edad,Direccion=@Direccion WHERE CodigoAlumno=@Codigo", cn);

            cmd.Parameters.AddWithValue("@PN", pn);
            cmd.Parameters.AddWithValue("@SN", sn);
            cmd.Parameters.AddWithValue("@PA", pa);
            cmd.Parameters.AddWithValue("@SA", sa);
            cmd.Parameters.AddWithValue("@Edad", edad);
            cmd.Parameters.AddWithValue("@Direccion", direccion);
            cmd.Parameters.AddWithValue("@Codigo", codigo);

            cmd.ExecuteNonQuery();

            cn.Close();

            GridView1.EditIndex = -1;

            cargar();
        }
    }
}