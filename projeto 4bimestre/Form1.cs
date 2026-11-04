/*Colegio Técnico Antônio Teixeira Fernandes (Univap)
 * Curso Técnico em Informática - Data de Entrega: 11/04/2026
 * Autores do Projeto: Mateus Todeschini Monteiro
 *                     Heitor Pinheiro de Souza
 * Turma: 3I
 * Atividade Proposta em aula
 * Observação: <colocar se houver>
 * 
 * 
 * ******************************************************************/
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace projeto_4bimestre
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcessar_Click(object sender, EventArgs e)
        {
            ProcessarImagens();
        }

        private void ProcessarImagens()
        {
            Bitmap colorida = new Bitmap("C:\\Imagens\\Im.jpg");
            Bitmap balao = new Bitmap("C:\\Imagens\\Balao.jpg");
            Bitmap homem = new Bitmap("C:\\Imagens\\homem.jpg");
            Bitmap aviao = new Bitmap("C:\\Imagens\\Aviao2.jpg");

            
            JuntarImagens(colorida, balao, 500, 0, 40, 115, 110, 170, 170, 230);
            JuntarImagens(colorida, homem, 500, 505, 146, 186, 124, 164, 87, 127);
            JuntarImagens(colorida, aviao, 190, 0, 40, 85, 125, 170, 190, 235);

            Bitmap brilho = AumentarBrilho(colorida, 85);
            Bitmap cinza = GerarCinza(colorida);
            Bitmap binaria = GerarBinaria(cinza, 126);
            Bitmap rotacao = Rotacionar(cinza);

            SalvarImagem(colorida, "C:\\Imagens\\01_Colorida.jpg");
            SalvarImagem(brilho, "C:\\Imagens\\02_Brilho85.jpg");
            SalvarImagem(cinza, "C:\\Imagens\\03_Cinza.jpg");
            SalvarImagem(binaria, "C:\\Imagens\\04_Binaria.jpg");
            SalvarImagem(rotacao, "C:\\Imagens\\05_Rotacao.jpg");

            MostrarImagem(picColorida, "C:\\Imagens\\01_Colorida.jpg");
            MostrarImagem(picBrilho, "C:\\Imagens\\02_Brilho85.jpg");
            MostrarImagem(picCinza, "C:\\Imagens\\03_Cinza.jpg");
            MostrarImagem(picBinaria, "C:\\Imagens\\04_Binaria.jpg");
            MostrarImagem(picRotacao, "C:\\Imagens\\05_Rotacao.jpg");
            lblStatus.Text = "Concluído! As 5 imagens foram salvas em C:\\Imagens.";
        }

        private void SalvarImagem(Bitmap imagem, string caminho)
        {
            imagem.Save(caminho);
        }

        private void MostrarImagem(PictureBox quadro, string caminho)
        {
            quadro.Load(caminho);
        }

        int larguraOriginal = 1120;
        int alturaOriginal = 630;

        private void Form1_Resize(object sender, EventArgs e)
        {
            
        }

        private void EscalarPosicao(Control controle, int x, int y, float sx, float sy)
        {
            controle.Location = new Point((int)(x * sx), (int)(y * sy));
        }

        private void EscalarControle(Control controle, int x, int y,
            int largura, int altura, float sx, float sy)
        {
            EscalarPosicao(controle, x, y, sx, sy);
            controle.Size = new Size((int)(largura * sx), (int)(altura * sy));
        }

        public Color cores(int r, int g, int b)
        {
            Color cor = new Color();
            cor = Color.FromArgb(r, g, b);
            return cor;
        }

        public Point[] poligono(int[] x, int[] y)
        {
            int tamanho_x_y = x.Length;
            Point[] pontos = new Point[tamanho_x_y];

            for (int i = 0; i < tamanho_x_y; i++)
            {
                Point point1 = new Point(x[i], y[i]);
                pontos[i] = point1;
            }

            return pontos;
        }

        public Color clareiaCor(int r, int g, int b)
        {
            int rc = (r + 255 * 4) / 5;
            int gc = (g + 255 * 4) / 5;
            int bc = (b + 255 * 4) / 5;
            return cores(rc, gc, bc);
        }

        public Color acinzentaCor(int r, int g, int b)
        {
            int rc = (r * 85 + 128 * 15) / 100;
            int gc = (g * 85 + 128 * 15) / 100;
            int bc = (b * 85 + 128 * 15) / 100;
            return cores(rc, gc, bc);
        }

        private bool FiltrarFundo(Color cor, int rMin, int rMax,
            int gMin, int gMax, int bMin, int bMax)
        {
            return cor.R >= rMin && cor.R <= rMax
                && cor.G >= gMin && cor.G <= gMax
                && cor.B >= bMin && cor.B <= bMax;
        }

        private void JuntarImagens(Bitmap destino, Bitmap origem, int coluna, int linha,
            int rMin, int rMax, int gMin, int gMax, int bMin, int bMax)
        {
            for (int y = 0; y < origem.Height; y++)
            {
                for (int x = 0; x < origem.Width; x++)
                {
                    Color cor = origem.GetPixel(x, y);
                    if (!FiltrarFundo(cor, rMin, rMax, gMin, gMax, bMin, bMax))
                    {
                        int novoX = x + coluna;
                        int novoY = y + linha;
                        if (novoX >= 0 && novoX < destino.Width
                            && novoY >= 0 && novoY < destino.Height)
                        {
                            destino.SetPixel(novoX, novoY, cor);
                        }
                    }
                }
            }
        }

 
        private int LimitarIntensidade(int intensidade)
        {
            if (intensidade < 0)
                return 0;
            if (intensidade > 255)
                return 255;
            return intensidade;
        }

        private Bitmap AumentarBrilho(Bitmap imagem, int brilho)
        {
            Bitmap nova = new Bitmap(imagem.Width, imagem.Height);
            for (int y = 0; y < imagem.Height; y++)
            {
                for (int x = 0; x < imagem.Width; x++)
                {
                    Color cor = imagem.GetPixel(x, y);
                    int r = LimitarIntensidade(cor.R + brilho);
                    int g = LimitarIntensidade(cor.G + brilho);
                    int b = LimitarIntensidade(cor.B + brilho);
                    nova.SetPixel(x, y, cores(r, g, b));
                }
            }
            return nova;
        }

        private Bitmap GerarCinza(Bitmap imagem)
        {
            Bitmap nova = new Bitmap(imagem.Width, imagem.Height);
            for (int y = 0; y < imagem.Height; y++)
            {
                for (int x = 0; x < imagem.Width; x++)
                {
                    Color cor = imagem.GetPixel(x, y);
                    int cinza = (int)(cor.R * 0.30 + cor.G * 0.59 + cor.B * 0.11);
                    nova.SetPixel(x, y, cores(cinza, cinza, cinza));
                }
            }
            return nova;
        }

        private Bitmap GerarBinaria(Bitmap imagemCinza, int limiar)
        {
            Bitmap nova = new Bitmap(imagemCinza.Width, imagemCinza.Height);
            for (int y = 0; y < imagemCinza.Height; y++)
            {
                for (int x = 0; x < imagemCinza.Width; x++)
                {
                    int intensidade = imagemCinza.GetPixel(x, y).R;
                    int valor;
                    if (intensidade <= limiar)
                        valor = 0;
                    else
                        valor = 255;
                    nova.SetPixel(x, y, cores(valor, valor, valor));
                }
            }
            return nova;
        }

        private Bitmap Rotacionar(Bitmap imagem)
        {
            Bitmap nova = new Bitmap(imagem.Height, imagem.Width);
            for (int y = 0; y < imagem.Height; y++)
            {
                for (int x = 0; x < imagem.Width; x++)
                {
                    nova.SetPixel(y, x, imagem.GetPixel(x, y));
                }
            }
            return nova;
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
