using CadetsEfModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadetWinApp
{
    public partial class CadetForm : Form
    {
        private CadetsContext? dbContext;

        public CadetForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            this.dbContext = new CadetsContext();

            // Uncomment the line below to start fresh with a new database.
            // this.dbContext.Database.EnsureDeleted();
            this.dbContext.Database.EnsureCreated();

            this.dbContext.Cadets.Load();

            this.cadetBindingSource.DataSource = dbContext.Cadets.Local.ToBindingList();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            this.dbContext?.Dispose();
            this.dbContext = null;
        }

        private List<CadetQualification> GetQualificationsForCadet(int cadetId)
        {
            using var db = new CadetsContext();

            return db.CadetQualifications
                .Include(cq => cq.Qualification)
                .Where(cq => cq.CadetId == cadetId)
                .ToList();
        }


        private void CadetdataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (this.dbContext == null)
                return;

            if (this.CadetdataGridView.CurrentRow == null)
                return;

            var cadet = this.CadetdataGridView.CurrentRow.DataBoundItem as Cadet;
            if (cadet == null)
                return;

            // Load qualifications for the selected cadet
            var qualifications = GetQualificationsForCadet(cadet.CadetId);

            // Bind to a DataGridView that shows the cadet's qualifications
            QualificationsdataGridView.DataSource = qualifications
                .Select(q => new
                {
                    Qualification = q.Qualification?.QualificationName,
                    Level = q.LevelAchieved.ToString(),
                    Date = q.DateAchieved.ToShortDateString()
                })
                .ToList();
        }
    }
}
