using System;
using System.Threading.Tasks;
using System.Numerics;
using Raylib_cs;

namespace POO
{
    internal class Program
    {
static void Main(string[] args)
{

    float velocidad = 0.0f;
    bool changed = false;

    Raylib.InitWindow(800, 480, "Carro juego");

    Automovil carro = new Automovil(new Vector2(400, 240), "./auto.png");
    while (!Raylib.WindowShouldClose())
    {
        bool moviendose = Raylib.IsKeyDown(KeyboardKey.W) || Raylib.IsKeyDown(KeyboardKey.S);
        float deltatime = Raylib.GetFrameTime();

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.White);

        carro.Update(deltatime, velocidad, carro.getEstado());
        carro.Draw();

        if (Raylib.IsKeyPressed(KeyboardKey.E))
        {
            if (carro.getEstado() != "Encendido")
                carro.encender();
            else
                carro.apagar();
        }

        if (Raylib.IsKeyDown(KeyboardKey.W))
        {
            bool ChangedDirection = false;
            if (moviendose)
                velocidad = velocidad >= 200.0f ? 200.0f : velocidad + 10f * deltatime;
            else
            {
                velocidad -= 50f * deltatime;
                if (velocidad < 0) velocidad = 0;
            }        
        }    
        else if (Raylib.IsKeyDown(KeyboardKey.S))
        {
            velocidad -= 150f * deltatime; 
            if (velocidad < 0) velocidad = 0; 
        }
        else
        {
            velocidad -= 50f * deltatime;
            if (velocidad < 0) velocidad = 0;
        }
    

        carro.acelerar(velocidad, deltatime, moviendose);
        Raylib.DrawText((carro.getKilometroRecorridos() * 100) + "Km", 12, 12, 20, Color.Black);
        Raylib.DrawText(velocidad + "Km/h", 12, 32, 20, Color.Black);
        Raylib.DrawText(carro.getEstado(), 12, 64, 20, Color.Green);
        Raylib.EndDrawing();
    }
    carro.Unload();
    Raylib.CloseWindow();
}
    }
}