using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyeping
{
    public partial class Form1 : Form
    {
        // Variables globales
        int velocidadX = 4;
        int velocidadY = 4;
        int puntaje = 0;
        bool moveLeft = false;
        bool moveRight = false;

        // Posiciones/valores iniciales para reinicio
        readonly Point initialBallPos = new Point(242, 192);
        readonly Point initialPlayerPos = new Point(200, 360);
        readonly Point initialCPUPos = new Point(200, 40);
        readonly int initialVelX = 4;
        readonly int initialVelY = 4;

        public Form1()
        {
            InitializeComponent();

            // Evitar que el botón retenga el foco al iniciar o después de pulsarlo
            btnRestart.TabStop = false;

            // Asegurar timers activos
            tmrBall.Enabled = true;
            tmrPlayerMove.Enabled = true;
            tmrCPU.Enabled = true;
        }

        // Tick: mueve la pelota
        private void tmrBall_Tick(object sender, EventArgs e)
        {
            // Mover pelota según velocidad
            picBall.Left += velocidadX;
            picBall.Top += velocidadY;

            // Rebote en paredes laterales
            if (picBall.Left <= 0 || picBall.Right >= this.ClientSize.Width)
            {
                velocidadX = -velocidadX;
            }

            // Rebote en techo
            if (picBall.Top <= 0)
            {
                velocidadY = Math.Abs(velocidadY);
            }

            // Rebote en paleta CPU (arriba)
            if (picBall.Bounds.IntersectsWith(picCPU.Bounds))
            {
                velocidadY = Math.Abs(velocidadY);
            }

            // Rebote en paleta jugador (abajo)
            if (picBall.Bounds.IntersectsWith(picPlayer.Bounds))
            {
                velocidadY = -Math.Abs(velocidadY);
                puntaje += 1;
                lblScore.Text = "Puntaje: " + puntaje.ToString();
            }

            // Comprobar si la pelota cayó por debajo (pérdida)
            if (picBall.Top + picBall.Height >= this.ClientSize.Height)
            {
                // Detener timers y avisar
                tmrBall.Enabled = false;
                tmrPlayerMove.Enabled = false;
                tmrCPU.Enabled = false;
                MessageBox.Show("¡Perdiste!");
            }
        }

        // KeyDown: activar movimiento a la izquierda/derecha
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveLeft = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                moveRight = true;
            }
        }

        // KeyUp: desactivar movimiento
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveLeft = false;
            }
            else if (e.KeyCode == Keys.Right)
            {
                moveRight = false;
            }
        }

        // Tick: mueve la paleta del jugador en base a booleans activados por teclado
        private void tmrPlayerMove_Tick(object sender, EventArgs e)
        {
            int speed = 8;
            if (moveLeft)
            {
                picPlayer.Left -= speed;
            }
            if (moveRight)
            {
                picPlayer.Left += speed;
            }

            // Limitar paleta dentro del área del formulario
            if (picPlayer.Left < 0) picPlayer.Left = 0;
            if (picPlayer.Right > this.ClientSize.Width) picPlayer.Left = this.ClientSize.Width - picPlayer.Width;
        }

        // Tick opcional: movimiento simple de la paleta CPU para seguir la pelota
        private void tmrCPU_Tick(object sender, EventArgs e)
        {
            int cpuSpeed = 6;
            int ballCenterX = picBall.Left + picBall.Width / 2;
            int cpuCenterX = picCPU.Left + picCPU.Width / 2;

            if (ballCenterX < cpuCenterX)
            {
                picCPU.Left -= cpuSpeed;
            }
            else if (ballCenterX > cpuCenterX)
            {
                picCPU.Left += cpuSpeed;
            }

            // Limitar paleta CPU dentro del cliente
            if (picCPU.Left < 0) picCPU.Left = 0;
            if (picCPU.Right > this.ClientSize.Width) picCPU.Left = this.ClientSize.Width - picCPU.Width;
        }

        // Click del botón Reiniciar
        private void btnRestart_Click(object sender, EventArgs e)
        {
            // Reposicionar objetos a estado inicial
            picBall.Location = initialBallPos;
            picPlayer.Location = initialPlayerPos;
            picCPU.Location = initialCPUPos;

            // Resetear variables
            velocidadX = initialVelX;
            velocidadY = initialVelY;
            puntaje = 0;
            lblScore.Text = "Puntaje: 0";

            // Reactivar timers
            tmrBall.Enabled = true;
            tmrPlayerMove.Enabled = true;
            tmrCPU.Enabled = true;

            // Asegurar que no queden teclas activas
            moveLeft = false;
            moveRight = false;
        }
    }
}
