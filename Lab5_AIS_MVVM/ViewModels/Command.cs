using System;
using System.Windows.Input;

namespace ViewModels
{
    /// <summary>Связывает кнопку WPF с действием без передачи нетипизированных данных.</summary>
    public class Command : ICommand
    {
        private readonly Action action;
        /// <summary>Сохраняет действие, выполняемое командой.</summary>
        /// <param name = "action">Действие модели представления без параметров.</param>
        public Command(Action action)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            this.action = action;
        }

        /// <summary>Требуемое WPF событие; доступность этих команд постоянна.</summary>
        public event EventHandler CanExecuteChanged
        {
            add
            {
            }

            remove
            {
            }
        }

        /// <summary>Выполняет сохранённое действие.</summary>
        public void Execute()
        {
            action();
        }

        /// <summary>Разрешает вызов команды; данные проверяются при выполнении.</summary>
        /// <param name = "parameter">Обязательный параметр ICommand, который не используется.</param>
        /// <returns>Всегда true.</returns>
        bool ICommand.CanExecute(object parameter)
        {
            return true;
        }

        /// <summary>Вызывает действие через стандартный контракт WPF.</summary>
        /// <param name = "parameter">Обязательный параметр ICommand, который не используется.</param>
        void ICommand.Execute(object parameter)
        {
            Execute();
        }
    }
}
