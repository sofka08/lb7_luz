using System;
using System.Windows.Forms;

namespace lb7_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. сборка 10 чисел в массив
                int[] numbers = new int[10];
                numbers[0] = int.Parse(txt1.Text);
                numbers[1] = int.Parse(txt2.Text);
                numbers[2] = int.Parse(txt3.Text);
                numbers[3] = int.Parse(txt4.Text);
                numbers[4] = int.Parse(txt5.Text);
                numbers[5] = int.Parse(txt6.Text);
                numbers[6] = int.Parse(txt7.Text);
                numbers[7] = int.Parse(txt8.Text);
                numbers[8] = int.Parse(txt9.Text);
                numbers[9] = int.Parse(txt10.Text);

                lstResults.Items.Clear(); // очистка списка перед выводом

                // 2. создание вспомогательного массива "посещенных" элементов
                // он будет хранить 'true', если мы уже посчитали это число
                bool[] counted = new bool[10];

                // 3. вложенные циклы для подсчета
                for (int i = 0; i < numbers.Length; i++)
                {
                    // если это число уже считали раньше, просто пропускаем его
                    if (counted[i] == true)
                        continue;

                    int count = 1; // минимум один раз число точно встречается (это оно само)

                    // внутренний цикл: поиск таких же чисел дальше по массиву
                    for (int j = i + 1; j < numbers.Length; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            count++;
                            counted[j] = true; // помечаем, что это число на позиции j мы уже учли
                        }
                    }

                    // вывод результата в список
                    lstResults.Items.Add($"Число {numbers[i]} встречается {count} раз(а)");
                }
            }
            catch
            {
                MessageBox.Show("Пожалуйста, заполните все 10 полей числами!");
            }
        }
      
        // Общий обработчик для всех текстовых полей
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Если нажата стрелка ВНИЗ
            if (e.KeyCode == Keys.Down)
            {
                // Переместить фокус на следующий элемент в порядке табуляции
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true; // Сказать системе, что мы сами обработали нажатие
            }
            // Если нажата стрелка ВВЕРХ
            else if (e.KeyCode == Keys.Up)
            {
                // Переместить фокус на предыдущий элемент
                this.SelectNextControl((Control)sender, false, true, true, true);
                e.Handled = true;
            }
        }
    }
}
 