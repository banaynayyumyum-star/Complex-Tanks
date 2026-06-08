using System;
using System.Numerics;
using Raylib_cs;

namespace Program
{
    public class Tank
    {
        // Sets up starting tank position using a Complex vector
        public Complex tankPosition { get; set; }
        public Complex tankDirection { get; set; }
        public double tankSpeed { get; set; }
        public Color tankColour { get; set; }

        private readonly Complex rotateLeft = new Complex(0.9994, -0.0349);
        private readonly Complex rotateRight = new Complex(0.9994, 0.0349);

        public Tank(double startX, double startY, Color colour, double speed)
        {
            tankPosition = new Complex(startX, startY);
            tankDirection = new Complex(1, 0);
            tankColour = colour;
            tankSpeed = speed;

        }
        public void Update(KeyboardKey upKey, KeyboardKey downKey, KeyboardKey leftKey, KeyboardKey rightKey)
        {
            if (Raylib.IsKeyDown(leftKey))
                tankDirection *= rotateLeft;
            if (Raylib.IsKeyDown(rightKey))
                tankDirection *= rotateRight;

            tankDirection /= tankDirection.Magnitude;

            if (Raylib.IsKeyDown(upKey))
                tankPosition += tankDirection * tankSpeed;
            if (Raylib.IsKeyDown(downKey))
                tankPosition -= tankDirection * tankSpeed;

            double x = tankPosition.Real;
            double y = tankPosition.Imaginary;

            if (x < 0)
                x = 0;
            if (x > 1920 - 20)
                x = 1920 - 20;

            if (y < 0)
                y = 0;
            if (y > 1000 - 20)
                y = 1000 - 20;

            tankPosition = new Complex(x, y);
        }
        public void Draw()
        {
            int posX = (int)tankPosition.Real;
            int posY = (int)tankPosition.Imaginary;

            Raylib.DrawRectangle(posX, posY, 20, 20, tankColour);

            int centerX = posX + 10;
            int centerY = posY + 10;
            int gunEndX = centerX + (int)(tankDirection.Real * 30);
            int gunEndY = centerY + (int)(tankDirection.Imaginary * 30);

            Raylib.DrawLineEx(new Vector2(centerX, centerY), new Vector2(gunEndX, gunEndY), 6.0f, Raylib_cs.Color.Black);
        }
        public static bool CheckCollision(Complex pos1, int width1, int height1, Complex pos2, int width2, int height2)
        {
            double left1 = pos1.Real;
            double right1 = pos1.Real + width1;
            double top1 = pos1.Imaginary;
            double bottom1 = pos1.Imaginary + height1;

            double left2 = pos2.Real;
            double right2 = pos2.Real + width2;
            double top2 = pos2.Imaginary;
            double bottom2 = pos2.Imaginary + height2;

            if (right1 < left2)
                return false;
            if (left1 > right2)
                return false;
            if (bottom1 < top2)
                return false;
            if (top1 > bottom2)
                return false;

            return true;
        }

    }

    public class Game
    {
        public static void Main()
        {
            Raylib.InitWindow(1400, 800, "Complex Tanks");
            Raylib.SetTargetFPS(120);

            Tank player1 = new Tank(150, 100, Color.Red, 2);
            Tank player2 = new Tank(650, 100, Color.Blue, 2);

            while (!Raylib.WindowShouldClose())
            {
                Complex player1OldPos = player1.tankPosition;
                Complex player2OldPos = player2.tankPosition;

                player1.Update(KeyboardKey.W, KeyboardKey.S, KeyboardKey.A, KeyboardKey.D);
                player2.Update(KeyboardKey.Up, KeyboardKey.Down, KeyboardKey.Left, KeyboardKey.Right);


                if (Tank.CheckCollision(player1.tankPosition, 20, 20, player2.tankPosition, 20, 20))
                {
                    player1.tankPosition = player1OldPos;
                }

                if (Tank.CheckCollision(player2.tankPosition, 20, 20, player1.tankPosition, 20, 20))
                {
                    player2.tankPosition = player2OldPos;
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.DarkGray);

                player1.Draw();
                player2.Draw();

                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();
        }
    }
}