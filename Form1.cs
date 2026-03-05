namespace PruebaWinForms
{
    public partial class Form1 : Form
    {
        public int Count { get; set; }
        public Form1()
        {
            InitializeComponent();
            Count = 0;
            IncicializarBoton();
        }
        private void IncicializarBoton()//Para iniciar un boton
        {
            Button btnMostrarEtiqueta = new Button();
            btnMostrarEtiqueta.Text = "Mostrar";
            btnMostrarEtiqueta.Size = new Size(500, 250);
            btnMostrarEtiqueta.Location = new Point(50, 200);
            btnMostrarEtiqueta.Click += Mostrar_Etiqueta;
            btnMostrarEtiqueta.Click += button1_Click;
            this.Controls.Add(btnMostrarEtiqueta);//Controls es una lista interna
        }
        private void Mostrar_Etiqueta(object sender, EventArgs e)//evento del boton
        {
            Label lblEtiqueta = new Label();
            lblEtiqueta.Text = "Soy una etiqueta";
            lblEtiqueta.ForeColor = Color.White;// tiene coleccion de colores
            lblEtiqueta.Size = new Size(100, 50);//si el texto no sale completo es por el tamaño dado aqui
            lblEtiqueta.Location = new Point(400, 50);
            this.Controls.Add(lblEtiqueta);                  
        }
        private void Form1_Load (object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            Count++;
            button1.Text = Count.ToString;
        }

    }
}
