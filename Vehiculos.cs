using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;
using System.Numerics;

namespace POO
{
    public class Vehiculos
    {

        public string marca;
        public string modelo;
        public string anioFabricacion;
        public string color;
        public string matricula;
        public bool tieneLuces;
        public string tipo;
        public string maxVelocity;
        public bool esElectrico;
        public string placa;
        private bool estado;

        protected Texture2D sprite;
        protected Vector2 position;
        private float speed = 200f;
        protected float rotation = 0f;
        

        public Vehiculos(Vector2 startPosition, string spritePath = "./auto.png")
        {
            
            sprite = Raylib.LoadTexture(spritePath);
            position = startPosition;
        }

        public bool encender()
        {
            
            return this.estado = true;
        }

        public bool apagar()
        {

            return this.estado = false;
        }

        public string getEstado()
        {
            if(this.estado == true)
            {
                return "Encendido";
            }

            return "Apagado";
        }

        public void Update(float dt, float velocidad, string estado)
        {
            if (estado != "Encendido" || velocidad <= 0) return;
            if (Raylib.IsKeyDown(KeyboardKey.A)) rotation -= 120f * dt;
            if (Raylib.IsKeyDown(KeyboardKey.D)) rotation += 120f * dt;
            
            float rad = rotation * MathF.PI / 180f;
            Vector2 direction = new Vector2(MathF.Sin(rad), -MathF.Cos(rad));

            if (Raylib.IsKeyDown(KeyboardKey.W))
                position += direction * velocidad * dt;
            else if (Raylib.IsKeyDown(KeyboardKey.S))
                position -= direction * velocidad * dt;
            else if (velocidad > 0)
                position += direction * velocidad * dt;
            else if (velocidad < 0)
                position -= direction * MathF.Abs(velocidad) * dt;
        }

        public void Draw()
        {
            Rectangle source = new Rectangle(0, 0, sprite.Width, sprite.Height);
            Rectangle dest = new Rectangle(position.X, position.Y, sprite.Width, sprite.Height);
            Vector2 origin = new Vector2(sprite.Width / 2f, sprite.Height / 2f);
            Raylib.DrawTexturePro(sprite, source, dest, origin, rotation, Color.White);
        }

        public void Unload()
        {
            Raylib.UnloadTexture(sprite);
        }

    }

    public class Automovil : Vehiculos
    {
        private int cantRuedas;
        public int cantPuertas;
        public string uso;
        public string segmento;
        public string motor;
        public string tipoCombustible;
        public bool tieneEspejos;
        public int pasajeros;
        private float kilometraje;
        string nombre = "Coshita";


        public Automovil(Vector2 startPosition, string spritePath) : base(startPosition, spritePath) {}
       
        public void acelerar(float velocidad, float tiempo, bool moviendose)
        {
            if (this.getEstado() == "Encendido" && moviendose && velocidad > 0)
                this.kilometraje += velocidad * tiempo / 1000;
        }

        public float getKilometroRecorridos()
        {
            return this.kilometraje; 
        }


    }
}
