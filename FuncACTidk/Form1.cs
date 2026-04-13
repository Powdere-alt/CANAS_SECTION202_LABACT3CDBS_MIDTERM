using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace FuncACTidk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private bool IsEmpty(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        private bool IsNumeric(string value)
        {
            return double.TryParse(value, out _);
        }

        private string Affordability(double budget, double cost)
        {
            string status = "Affordable";
            if (budget > cost) { return status; }

            else if (budget == cost)
            {
                return "Critical";
            }

            else
            {
                return "Not affordable";

            }

        }
        private string ComputePriority(int importance, string urgency)
        {
            double imp_butdouble = Convert.ToDouble(importance);
            double total = imp_butdouble * 0.50;
            double urgenc = 0;
            if (urgency == "Low") { urgenc += 2; }
            else if (urgency == "Medium") { urgenc += 3; }
            else { urgenc += 5; }
            double real = total + urgenc;

            if (real <= 4)
            {
                return $"Low Priority, Score is {real}";
            }
            else if (real <= 7)
            {
                return $"Medium Priority, Score is {real}";
            }
            else { return $"High Priority, Score is {real}"; }
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low")
            {
                return "Safe";
            }
            else if (riskLevel == "Medium")
            {
                return "Moderate";
            }
            else { return "High Risk"; }
        }

        private string GenerateDecision()
        {
            return "";
        }

        private string GenerateDecision(string affordability, string priorityResult, string riskResult)
        {
            bool isAffordable = affordability == "Affordable";
            bool isCritical = affordability == "Critical";
            bool isHighPrio = priorityResult.Contains("High Priority");
            bool isMediumPrio = priorityResult.Contains("Medium Priority");
            bool isSafe = riskResult == "Safe";
            bool isModerate = riskResult == "Moderate";
            bool isHighRisk = riskResult == "High Risk";

            if (!isAffordable && !isCritical && isHighRisk) return "Not Recommended";
            if (isAffordable && isHighPrio && (isSafe || isModerate)) return "Proceed Immediately";
            if ((isAffordable || isCritical) && (isModerate || isHighRisk || isMediumPrio)) return "Proceed with Caution";
            if (isCritical || isHighRisk) return "Delay Decision";

            return "Proceed with Caution";
        }

        private string GenerateExplanation(string affordability, string riskResult, string decision)
        {
            string affMsg = affordability == "Affordable" ? "The budget is greater than the cost | "
                          : affordability == "Critical" ? "If you do this you will be broke | "
                          : "If you do this you wont be able to afford to be broke | ";

            string riskMsg = riskResult == "Safe" ? "Risk levels are within acceptable limits. | "
                           : riskResult == "Moderate" ? "There is some risk involved | "
                           : "SOOO Risky |";

            string decisionMsg = decision == "Proceed Immediately" ? "GO GO GO"
                               : decision == "Proceed with Caution" ? "Slight Risk"
                               : decision == "Delay Decision" ? "Dont decide Right now"
                               : "Dont Do it";

            return $"{affMsg} {riskMsg} {decisionMsg}";
        }

        private void DisplayResult(string affordability, string priorityResult,string riskResult, string decision, string explanation)
        {
            txtOutput.Text =
                $"Affordability : {affordability}\r\n" +
                $"Priority      : {priorityResult}\r\n" +
                $"Risk Level    : {riskResult}\r\n" +
                $"Final Decision: {decision}\r\n" +
                $"\r\nExplanation: {explanation}";
        }

        private void Reset()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtOutput.Clear();
            lstImportance.ClearSelected();
            lstUrgency.ClearSelected();
            lstRiskLevel.ClearSelected();
        }
        private void btnEvaluate_Click_1(object sender, EventArgs e)
        {
            string budgetInput = txtBudget.Text.Trim();
            string costInput = txtCost.Text.Trim();

            if (!IsNumeric(budgetInput) || !IsNumeric(costInput))
            {
                MessageBox.Show("Budget and Cost must be valid numbers.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = double.Parse(budgetInput);
            double cost = double.Parse(costInput);
            int importance = int.Parse(lstImportance.SelectedItem.ToString());
            string urgency = lstUrgency.SelectedItem.ToString();
            string riskLevel = lstRiskLevel.SelectedItem.ToString();

            string affordability = Affordability(budget, cost);
            string priorityResult = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(riskLevel);
            string decision = GenerateDecision(affordability, priorityResult, riskResult);
            string explanation = GenerateExplanation(affordability, riskResult, decision);

            DisplayResult(affordability, priorityResult, riskResult, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
    }
