namespace MongoPrueba
{
    public partial class Form1 : Form
    {
        Alumno _alumno;
        public Form1()
        {
            _alumno = new Alumno();
            InitializeComponent();
            DgvAlumnos.DataSource = _alumno.ObtenerTodos();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            
            _alumno.Matricula = TxtMatricula.Text;
            _alumno.Nombre = TxtNombre.Text;

            _alumno.Agregar(_alumno);

            DgvAlumnos.DataSource = _alumno.ObtenerTodos();
        }
    }
}
