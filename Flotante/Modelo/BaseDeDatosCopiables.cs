using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Flotante.Modelo
{
    internal class BaseDeDatosCopiables
    {
        public static readonly string dbFile = "Flotante.db";
        public static readonly string stringConexion = $"Data Source={dbFile};Version=3;";

        public BaseDeDatosCopiables(string dbFile = "Flotante.db")
        {
            BaseInicial(dbFile);
        }
        private void BaseInicial(string dbFile)
        {
            if (!System.IO.File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);

                using (var con = new SQLiteConnection(stringConexion))
                {
                    con.Open();

                    string query = @"
                        CREATE TABLE CATEGORIA (
                            id_categoria INTEGER PRIMARY KEY AUTOINCREMENT, 
                            nombre TEXT NOT NULL,
                            id_categoria_padre INTEGER,
                            FOREIGN KEY (id_categoria_padre) REFERENCES CATEGORIA(id_categoria));

                        CREATE TABLE COPIABLES (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            nombre TEXT NOT NULL,
                            contenido TEXT NOT NULL,
                            id_categoria INTEGER,
                            fecha_agregado TEXT,
                            FOREIGN KEY (id_categoria) REFERENCES CATEGORIA(id_categoria));";
    
                        //INSERT INTO CATEGORIA (nombre) VALUES
                        //    ('YOUTUBE'),
                        //    ('Estudios'),
                        //    ('ChatGpt'),
                        //    ('C#'),
                        //    ('Java'),
                        //    ('LoL');

                        //INSERT INTO COPIABLES (nombre, contenido, id_categoria, fecha_agregado) VALUES 
                        //    ('Ventana Mensaje', 'MessageBox.Show("");', 4, '2025-09-01'),
                        //    ('String a portapapeles', 'Clipboard.SetText();', 4, '2025-09-03'),
                        //    ('Video para ver después', 'https://www.youtube.com/watch?v=aPYAGs-GYE0', 1, '2025-09-03'),
                        //    ('Fin', 'gg adc dif', 6, '2025-09-05'),
                        //    ('Sout', 'System.out.println("");', 5, '2025-09-06');

                        //INSERT INTO COPIABLES (nombre, contenido, fecha_agregado) VALUES 
                        //    ('1','1111','2025-09-28'),
                        //    ('2','2222','2025-09-27');";
                    using (var cmd = new SQLiteCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            AsegurarMigraciones();
        }

        private void AsegurarMigraciones()
        {
            using SQLiteConnection con = new SQLiteConnection(stringConexion);
            con.Open();

            using SQLiteCommand pragma = new SQLiteCommand("PRAGMA table_info(CATEGORIA)", con);
            using SQLiteDataReader reader = pragma.ExecuteReader();

            bool tieneCategoriaPadre = false;
            while (reader.Read())
            {
                if (string.Equals(reader["name"]?.ToString(), "id_categoria_padre", StringComparison.OrdinalIgnoreCase))
                {
                    tieneCategoriaPadre = true;
                    break;
                }
            }

            reader.Close();

            if (!tieneCategoriaPadre)
            {
                using SQLiteCommand cmd = new SQLiteCommand("ALTER TABLE CATEGORIA ADD COLUMN id_categoria_padre INTEGER", con);
                cmd.ExecuteNonQuery();
            }
        }





    }
}
