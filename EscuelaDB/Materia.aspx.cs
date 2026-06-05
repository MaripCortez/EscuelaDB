using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace EscuelaCRUD
{
    public partial class Materia : System.Web.UI.Page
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
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Materia", cn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView1.DataSource = dt;

            GridView1.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Materia VALUES(@Codigo,@Nombre,@UV,@Pre)", cn);

            cmd.Parameters.AddWithValue("@Codigo", txtCodigoMateria.Text);

            cmd.Parameters.AddWithValue("@Nombre", txtNombreMateria.Text);

            cmd.Parameters.AddWithValue("@UV", txtUV.Text);

            cmd.Parameters.AddWithValue("@Pre", txtPrerequisitos.Text);

            cmd.ExecuteNonQuery();

            cn.Close();

            cargar();
        }

        protected void GridView1_RowDeleting(object sender,
        System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            string codigo = GridView1.DataKeys[e.RowIndex].Value.ToString();

            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Materia WHERE CodigoMateria=@Codigo", cn);

            cmd.Parameters.AddWithValue("@Codigo", codigo);

            cmd.ExecuteNonQuery();

            cn.Close();

            cargar();
        }

        protected void GridView1_RowEditing(object sender,
        System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;

            cargar();
        }

        protected void GridView1_RowCancelingEdit(object sender,
        System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;

            cargar();
        }

        protected void GridView1_RowUpdating(object sender,
        System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            string codigo = GridView1.DataKeys[e.RowIndex].Value.ToString();

            GridViewRow row = GridView1.Rows[e.RowIndex];

            string nombre = ((System.Web.UI.WebControls.TextBox)
            row.Cells[1].Controls[0]).Text;

            string uv = ((System.Web.UI.WebControls.TextBox)
            row.Cells[2].Controls[0]).Text;

            string pre = ((System.Web.UI.WebControls.TextBox)
            row.Cells[3].Controls[0]).Text;

            cn.Open();

            SqlCommand cmd = new SqlCommand(
            "UPDATE Materia SET NombreMateria=@Nombre,UV=@UV,Prerequisitos=@Pre WHERE CodigoMateria=@Codigo", cn);

            cmd.Parameters.AddWithValue("@Nombre", nombre);

            cmd.Parameters.AddWithValue("@UV", uv);

            cmd.Parameters.AddWithValue("@Pre", pre);

            cmd.Parameters.AddWithValue("@Codigo", codigo);

            cmd.ExecuteNonQuery();

            cn.Close();

            GridView1.EditIndex = -1;

            cargar();
        }
    }
}