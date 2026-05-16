using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using Xamarin.Forms;
using DBSqLite.Models;
using System.Threading.Tasks;

namespace DBSqLite.Data
{
    public class SQLiteHelper
    {
        SQLiteAsyncConnection db;

        public SQLiteHelper(string dbPath)
        {
            db = new SQLiteAsyncConnection(dbPath);
            db.CreateTableAsync<Estudiante>().Wait();
        }

        public Task<int> GuardarEstudianteAsync(Estudiante Est)
        {
            if(Est.EstudianteId == 0)
            {
                return db.UpdateAsync(Est);
            }
            else
            {
                return  db.InsertAsync(Est);
            }
        }

        public Task<List<Estudiante>> ObtenerEstudianteAsync()
        {
            return db.Table<Estudiante>().ToListAsync();
        }

        public Task<Estudiante> ObtenerEstudianteporIdAsync(int Estudianteid)
        {
            return db.Table<Estudiante>().Where(a => a.EstudianteId == Estudianteid).FirstOrDefaultAsync();
        }

        public Task<int> EliminarEstudianteAsync(Estudiante Est)
        {
            return db.DeleteAsync(Est);
        }
    }
}
