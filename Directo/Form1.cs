using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Directo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridViews();
        }
        private void ConfigurarDataGridViews()
        {
            dgvDatos.AllowUserToAddRows = true;
            dgvDatos.AllowUserToDeleteRows = true;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.MultiSelect = false;
            dgvDatos.Columns.Clear();
            dgvDatos.Columns.Add("Datos", "Contenido del archivo");

            dgvPropiedades.AllowUserToAddRows = false;
            dgvPropiedades.AllowUserToDeleteRows = false;
            dgvPropiedades.ReadOnly = true;
            dgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPropiedades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPropiedades.MultiSelect = false;
            dgvPropiedades.Columns.Clear();
            dgvPropiedades.Columns.Add("Propiedad", "Propiedad");
            dgvPropiedades.Columns.Add("Valor", "Valor");

            dgvArchivos.AllowUserToAddRows = false;
            dgvArchivos.AllowUserToDeleteRows = false;
            dgvArchivos.ReadOnly = true;
            dgvArchivos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArchivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArchivos.MultiSelect = false;
            dgvArchivos.Columns.Clear();
            dgvArchivos.Columns.Add("Nombre", "Nombre del archivo");
            dgvArchivos.Columns.Add("Extensión", "Extensión");
            dgvArchivos.Columns.Add("Ubicación", "Ruta destino");
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridViews();
        }


        private void btnCrearArchivo_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, ObtenerContenido());
                MessageBox.Show("Archivo creado correctamente");
            }
        }
        private string ObtenerContenido()
        {
            string texto = "";
            foreach (DataGridViewRow row in dgvDatos.Rows)
            {
                if (!row.IsNewRow)
                    texto += row.Cells[0].Value + Environment.NewLine;
            }
            return texto;
        }
        
       
        private void Organizar(string archivo)
        {
            string extension = Path.GetExtension(archivo).ToLower();
            string basePath = Path.GetDirectoryName(archivo);
            string carpetaDestino;

            if (extension == ".txt" || extension == ".pdf" || extension == ".docx")
                carpetaDestino = Path.Combine(basePath, "Documentos");
            else if (extension == ".jpg" || extension == ".png")
                carpetaDestino = Path.Combine(basePath, "Imagenes");
            else if (extension == ".mp3")
                carpetaDestino = Path.Combine(basePath, "Musica");
            else if (extension == ".mp4")
                carpetaDestino = Path.Combine(basePath, "Videos");
            else
                carpetaDestino = Path.Combine(basePath, "Otros");

            if (!Directory.Exists(carpetaDestino))
                Directory.CreateDirectory(carpetaDestino);

            string destino = Path.Combine(carpetaDestino, Path.GetFileName(archivo));
            if (File.Exists(destino))
                File.Delete(destino);

            File.Move(archivo, destino);
            dgvArchivos.Rows.Add(Path.GetFileName(archivo), extension, carpetaDestino);
        }

        private void btnMover_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                File.Delete(ofd.FileName);
                MessageBox.Show("Archivo eliminado");
            }
        }

        private void btnOrganizarCarpeta_Click_1(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string[] archivos = Directory.GetFiles(fbd.SelectedPath);
                foreach (string archivo in archivos)
                {
                    Organizar(archivo);
                }
                MessageBox.Show("Carpeta organizada");
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                File.Delete(ofd.FileName);
                MessageBox.Show("Archivo eliminado");
            }
        }

        private void btnVerPropiedades_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FileInfo info = new FileInfo(ofd.FileName);
                dgvPropiedades.Rows.Clear();
                dgvPropiedades.Rows.Add("Nombre", info.Name);
                dgvPropiedades.Rows.Add("Extensión", info.Extension);
                dgvPropiedades.Rows.Add("Tamaño", info.Length + " bytes");
                dgvPropiedades.Rows.Add("Creación", info.CreationTime);
                dgvPropiedades.Rows.Add("Ubicación", info.DirectoryName);
            }
        }

        private void btnOrganizarArchivo_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Organizar(ofd.FileName);
                MessageBox.Show("Archivo organizado correctamente");
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(ofd.FileName, Path.Combine(fbd.SelectedPath, Path.GetFileName(ofd.FileName)), true);
                    MessageBox.Show("Archivo copiado");
                }
            }
        }

       
    }
}
