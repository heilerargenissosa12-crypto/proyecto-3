using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Timers;

namespace proyecto3
{
    public partial class Form1 : Form
    {
        private System.Timers.Timer animationTimer;
        private List<BouncingBall> balls;
        private Random random;
        private int ballCount = 30; // Más pelotas
        private Color[] ballColors = { Color.Red, Color.Blue, Color.Green, Color.Yellow, Color.Orange, Color.Purple, Color.Cyan, Color.Magenta, Color.Pink, Color.Lime };

        // Para modo slideshow
        private List<Image> images;
        private int currentImageIndex = 0;
        private System.Timers.Timer imageTimer;
        private bool isSlideshowMode = false;

        // Variables para controlar tiempos (AUMENTADOS)
        private int ballsDisplayTime = 15000; // 15 SEGUNDOS de pelotas
        private int imageDisplayTime = 5000;  // 5 SEGUNDOS de imágenes
        private DateTime modeStartTime;

        // Variable para detectar movimiento del mouse
        private Point? lastMousePosition = null;

        public Form1()
        {
            InitializeMyComponents();
            SetupScreenSaver();
        }

        private void InitializeMyComponents()
        {
            this.SuspendLayout();

            // Configuración del formulario para protector de pantalla
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;
            this.TopMost = true;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            // Eventos
            this.KeyDown += Form1_KeyDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseClick += Form1_MouseClick;

            this.ResumeLayout(false);
        }

        private void SetupScreenSaver()
        {
            random = new Random();

            // Inicializar pelotas que rebotan
            InitializeBouncingBalls();

            // Inicializar slideshow de imágenes
            InitializeSlideshow();

            // Empezar con pelotas
            isSlideshowMode = false;
            modeStartTime = DateTime.Now;

            // Timer para animación (más rápido para mejor fluidez)
            animationTimer = new System.Timers.Timer(20); // 20ms para ~50 FPS
            animationTimer.Elapsed += AnimationTimer_Elapsed;
            animationTimer.Start();

            // Timer para verificar cambio de modo
            imageTimer = new System.Timers.Timer(1000); // Revisar cada segundo
            imageTimer.Elapsed += ModeTimer_Elapsed;
            imageTimer.Start();
        }

        private void InitializeBouncingBalls()
        {
            balls = new List<BouncingBall>();

            for (int i = 0; i < ballCount; i++)
            {
                balls.Add(CreateNewBall());
            }
        }

        private BouncingBall CreateNewBall()
        {
            int size = random.Next(25, 80); // Pelotas más grandes
            int x = random.Next(size, this.ClientSize.Width - size);
            int y = random.Next(size, this.ClientSize.Height - size);
            int speedX = random.Next(3, 10) * (random.Next(2) == 0 ? 1 : -1);
            int speedY = random.Next(3, 10) * (random.Next(2) == 0 ? 1 : -1);
            Color color = ballColors[random.Next(ballColors.Length)];

            return new BouncingBall(x, y, size, speedX, speedY, color);
        }

        private void InitializeSlideshow()
        {
            images = new List<Image>();
            CreateSampleImages();
        }

        private void CreateSampleImages()
        {
            // Crear más imágenes de ejemplo
            for (int i = 0; i < 8; i++)
            {
                Bitmap bmp = new Bitmap(500, 400); // Imágenes más grandes
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    // Fondo degradado
                    Color color1 = Color.FromArgb(random.Next(50, 200), random.Next(50, 200), random.Next(50, 200));
                    Color color2 = Color.FromArgb(random.Next(50, 200), random.Next(50, 200), random.Next(50, 200));

                    using (Brush brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0), new Point(500, 400), color1, color2))
                    {
                        g.FillRectangle(brush, 0, 0, 500, 400);
                    }

                    // Texto principal
                    using (Font font = new Font("Arial", 28, FontStyle.Bold))
                    using (Brush brush = new SolidBrush(Color.White))
                    {
                        g.DrawString($"Protector {i + 1}", font, brush, 150, 150);
                    }

                    // Texto secundario
                    using (Font font = new Font("Arial", 14, FontStyle.Italic))
                    using (Brush brush = new SolidBrush(Color.LightYellow))
                    {
                        g.DrawString("Mueve el mouse para salir", font, brush, 150, 200);
                    }

                    // Dibujar formas geométricas
                    for (int j = 0; j < 15; j++)
                    {
                        int x = random.Next(500);
                        int y = random.Next(400);
                        int width = random.Next(40, 120);
                        int height = random.Next(40, 120);

                        using (Pen pen = new Pen(Color.FromArgb(150, random.Next(256), random.Next(256), random.Next(256)), 3))
                        {
                            switch (random.Next(3))
                            {
                                case 0:
                                    g.DrawRectangle(pen, x, y, width, height);
                                    break;
                                case 1:
                                    g.DrawEllipse(pen, x, y, width, height);
                                    break;
                                case 2:
                                    Point[] triangle = { new Point(x, y), new Point(x + width, y), new Point(x + width / 2, y + height) };
                                    g.DrawPolygon(pen, triangle);
                                    break;
                            }
                        }
                    }
                }
                images.Add(bmp);
            }
        }

        private void AnimationTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Actualizar posición de las pelotas
            foreach (var ball in balls)
            {
                ball.Update(this.ClientSize.Width, this.ClientSize.Height);
            }

            // Forzar redibujado
            this.Invoke(new Action(() => this.Refresh()));
        }

        private void ModeTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            TimeSpan elapsed = DateTime.Now - modeStartTime;

            if (isSlideshowMode)
            {
                // Si estamos en modo imagen y ha pasado el tiempo, cambiar a pelotas
                if (elapsed.TotalMilliseconds > imageDisplayTime)
                {
                    isSlideshowMode = false;
                    modeStartTime = DateTime.Now;

                    // Opcional: cambiar algunas pelotas para variedad
                    if (random.Next(5) == 0) // 20% de probabilidad
                    {
                        RefreshSomeBalls();
                    }
                }
            }
            else
            {
                // Si estamos en modo pelotas y ha pasado el tiempo, cambiar a imagen
                if (elapsed.TotalMilliseconds > ballsDisplayTime)
                {
                    isSlideshowMode = true;
                    currentImageIndex = (currentImageIndex + 1) % images.Count;
                    modeStartTime = DateTime.Now;
                }
            }
        }

        private void RefreshSomeBalls()
        {
            // Cambiar algunas pelotas para variedad
            for (int i = 0; i < 5; i++)
            {
                int index = random.Next(balls.Count);
                balls[index] = CreateNewBall();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (isSlideshowMode && images.Count > 0)
            {
                // Mostrar imagen del slideshow
                Image currentImage = images[currentImageIndex];
                int x = (this.ClientSize.Width - currentImage.Width) / 2;
                int y = (this.ClientSize.Height - currentImage.Height) / 2;
                g.DrawImage(currentImage, x, y);
            }
            else
            {
                // Dibujar pelotas que rebotan
                foreach (var ball in balls)
                {
                    ball.Draw(g);
                }

                // Dibujar información en esquina
                using (Font font = new Font("Arial", 14, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.White))
                {
                    string mode = isSlideshowMode ? "Imágenes" : "Pelotas";
                    TimeSpan remaining = isSlideshowMode ?
                        TimeSpan.FromMilliseconds(imageDisplayTime) - (DateTime.Now - modeStartTime) :
                        TimeSpan.FromMilliseconds(ballsDisplayTime) - (DateTime.Now - modeStartTime);

                    g.DrawString($"Modo: {mode}", font, brush, 10, 10);
                    g.DrawString($"Pelotas: {balls.Count}", font, brush, 10, 35);
                    g.DrawString($"Cambio en: {remaining.Seconds}s", font, brush, 10, 60);
                    g.DrawString("ESC, clic o mueve mouse para salir", font, brush, 10, 85);
                }
            }
        }

        // Eventos para salir del protector de pantalla
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (lastMousePosition.HasValue)
            {
                int deltaX = Math.Abs(e.X - lastMousePosition.Value.X);
                int deltaY = Math.Abs(e.Y - lastMousePosition.Value.Y);

                if (deltaX > 10 || deltaY > 10)
                    Application.Exit();
            }

            lastMousePosition = e.Location;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            animationTimer?.Stop();
            imageTimer?.Stop();

            foreach (var image in images)
            {
                image?.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    // Clase para las pelotas que rebotan (MEJORADA)
    public class BouncingBall
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int Size { get; set; }
        public float SpeedX { get; set; }
        public float SpeedY { get; set; }
        public Color Color { get; set; }
        public Color GlowColor { get; set; }

        public BouncingBall(float x, float y, int size, float speedX, float speedY, Color color)
        {
            X = x;
            Y = y;
            Size = size;
            SpeedX = speedX;
            SpeedY = speedY;
            Color = color;
            GlowColor = Color.FromArgb(100, color); // Efecto de resplandor
        }

        public void Update(int screenWidth, int screenHeight)
        {
            X += SpeedX;
            Y += SpeedY;

            // Rebotar en bordes
            if (X <= 0 || X >= screenWidth - Size)
            {
                SpeedX = -SpeedX;
                X = Math.Max(0, Math.Min(screenWidth - Size, X));
            }

            if (Y <= 0 || Y >= screenHeight - Size)
            {
                SpeedY = -SpeedY;
                Y = Math.Max(0, Math.Min(screenHeight - Size, Y));
            }
        }

        public void Draw(Graphics g)
        {
            // Dibujar resplandor
            using (Brush glowBrush = new SolidBrush(GlowColor))
            {
                g.FillEllipse(glowBrush, X - 5, Y - 5, Size + 10, Size + 10);
            }

            // Dibujar pelota principal
            using (Brush brush = new SolidBrush(Color))
            {
                g.FillEllipse(brush, X, Y, Size, Size);
            }

            // Borde blanco
            using (Pen pen = new Pen(Color.White, 2))
            {
                g.DrawEllipse(pen, X, Y, Size, Size);
            }

            // Reflejo
            using (Brush reflectionBrush = new SolidBrush(Color.FromArgb(100, Color.White)))
            {
                g.FillEllipse(reflectionBrush, X + Size / 4, Y + Size / 4, Size / 3, Size / 3);
            }
        }
    }
}