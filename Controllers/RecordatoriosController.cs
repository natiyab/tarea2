using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using tarea2.Models;
using Npgsql;
using System;
using System.Collections.Generic;

namespace tarea2.Controllers
{
    public class RecordatoriosController : Controller
    {
        private readonly string _connectionString;
        
        private readonly string _usuarioIdPrueba = "123e4567-e89b-12d3-a456-426614174000";

        public RecordatoriosController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SupabaseConnection");
        }

        
        public IActionResult Index()
        {
            List<RecordatorioViewModel> lista = new List<RecordatorioViewModel>();
            string query = "SELECT * FROM \"Mis Recordatorios\" ORDER BY \"Fecha del recordatorio\" ASC;";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    conn.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new RecordatorioViewModel
                            {
                                Id = Convert.ToInt64(reader["id"]),
                                Titulo = reader["Título"].ToString(),
                                Descripcion = reader["Descripción"] != DBNull.Value ? reader["Descripción"].ToString() : string.Empty,
                                FechaRecordatorio = Convert.ToDateTime(reader["Fecha del recordatorio"]),
                                Completado = Convert.ToBoolean(reader["completado"]),
                                Estado = reader["Estado"].ToString(),
                                Situacion = reader["Situación"].ToString()
                            });
                        }
                    }
                }
            }
            return View(lista);
        }

        // --- 2. CREAR ---
        [HttpGet]
        public IActionResult Create()
        {
            return View(new RecordatorioViewModel { FechaRecordatorio = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(RecordatorioViewModel model)
        {
            string query = "INSERT INTO recordatorios (usuario_id, titulo, descripcion, fecha_recordatorio, completado) VALUES (@usuario_id, @titulo, @descripcion, @fecha, @completado)";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario_id", Guid.Parse(_usuarioIdPrueba));
                    cmd.Parameters.AddWithValue("@titulo", model.Titulo);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(model.Descripcion) ? DBNull.Value : model.Descripcion);
                    cmd.Parameters.AddWithValue("@fecha", model.FechaRecordatorio.ToUniversalTime());
                    cmd.Parameters.AddWithValue("@completado", false);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // --- 3. EDITAR ---
        [HttpGet]
        public IActionResult Edit(long id)
        {
            RecordatorioViewModel modelo = new RecordatorioViewModel();
            string query = "SELECT id, titulo, descripcion, fecha_recordatorio, completado FROM recordatorios WHERE id = @id";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            modelo.Id = Convert.ToInt64(reader["id"]);
                            modelo.Titulo = reader["titulo"].ToString();
                            modelo.Descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString() : string.Empty;
                            modelo.FechaRecordatorio = Convert.ToDateTime(reader["fecha_recordatorio"]).ToLocalTime();
                            modelo.Completado = Convert.ToBoolean(reader["completado"]);
                        }
                    }
                }
            }
            return View(modelo);
        }

        [HttpPost]
        public IActionResult Edit(RecordatorioViewModel model)
        {
            string query = "UPDATE recordatorios SET titulo = @titulo, descripcion = @descripcion, fecha_recordatorio = @fecha, completado = @completado WHERE id = @id";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", model.Id);
                    cmd.Parameters.AddWithValue("@titulo", model.Titulo);
                    cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(model.Descripcion) ? DBNull.Value : model.Descripcion);
                    cmd.Parameters.AddWithValue("@fecha", model.FechaRecordatorio.ToUniversalTime());
                    cmd.Parameters.AddWithValue("@completado", model.Completado);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // --- 4. ELIMINAR ---
        [HttpPost]
        public IActionResult Delete(long id)
        {
            string query = "DELETE FROM recordatorios WHERE id = @id";

            using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}