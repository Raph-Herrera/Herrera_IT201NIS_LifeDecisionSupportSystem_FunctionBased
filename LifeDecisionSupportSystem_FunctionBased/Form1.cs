using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        bool IsNumeric(string input)
        {
            double temp;
            return double.TryParse(input, out temp);
        }

        string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost * 1.2)
                return "Affordable";
            else if (budget >= cost)
                return "Not Affordable";
            else
                return "Critical";
        }

        int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;

            if (urgency == "Low") urgencyWeight = 1;
            else if (urgency == "Medium") urgencyWeight = 2;
            else if (urgency == "High") urgencyWeight = 3;

            return importance * urgencyWeight;
        }

        string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            else if (riskLevel == "Medium") return "Moderate";
            else return "High Risk";
        }

        string GenerateDecision(string affordability, int priority, string risk)
        {
            if (affordability == "Affordable" && risk == "Safe" && priority >= 20)
                return "Proceed Immediately";

            else if (affordability != "Critical" && risk != "High Risk")
                return "Proceed with Caution";

            else if (risk == "High Risk")
                return "Delay Decision";

            else
                return "Not Recommended";
        }

        string GenerateExplanation(string affordability, int priority, string risk, string decision)
        {
            return "Based on affordability (" + affordability +
                   "), priority score (" + priority +
                   "), and risk (" + risk +
                   "), the system recommends: " + decision;
        }

        void DisplayResult(string affordability, int priority, string risk, string decision, string explanation)
        {
            lblResult.Text =
                "Affordability: " + affordability + "\n" +
                "Priority Score: " + priority + "\n" +
                "Risk Level: " + risk + "\n" +
                "Decision: " + decision + "\n" +
                "Explanation: " + explanation;
        }

        void ResetFields()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            lblResult.Text = "";
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text))
            {
                lblResult.Text = "Please fill all fields.";
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                lblResult.Text = "Invalid numeric input.";
                return;
            }

            double budget = Convert.ToDouble(txtBudget.Text);
            double cost = Convert.ToDouble(txtCost.Text);
            int importance = Convert.ToInt32(txtImportance.Text);
            string urgency = cmbUrgency.SelectedItem.ToString();
            string risk = cmbRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            int priority = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priority, riskResult);
            string explanation = GenerateExplanation(affordability, priority, riskResult, decision);

            DisplayResult(affordability, priority, riskResult, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFields();
        }
    }
}
