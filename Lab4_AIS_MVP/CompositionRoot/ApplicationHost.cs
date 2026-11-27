using System;
using Ninject;
using BusinessLogic;
using Shared;
using Presenter;
namespace CompositionRoot
{
    /// <summary>Отдельная точка сборки MVP; владеет контейнером и Presenter.</summary>
    public class ApplicationHost : IDisposable
    {
        private IKernel kernel; private ShopPresenter presenter;
        /// <summary>Соединяет представление, интерфейс модели и Presenter через Ninject.</summary>
        /// <param name="view">Экземпляр View, созданный программой.</param>
        public ApplicationHost(IShopView view)
        {
            kernel = new StandardKernel(new SimpleConfigModule());
            try { kernel.Bind<IShopView>().ToConstant(view); kernel.Bind<ShopPresenter>().ToSelf(); presenter = kernel.Get<ShopPresenter>(); }
            catch { kernel.Dispose(); throw; }
        }
        /// <summary>Запрашивает первоначальную отрисовку.</summary>
        public void Start() { presenter.Start(); }
        /// <summary>Отписывает Presenter, затем освобождает контейнер и ресурсы базы.</summary>
        public void Dispose() { presenter.Dispose(); kernel.Dispose(); }
    }
}
