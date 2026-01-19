namespace LazySloth.Ui.Panel
{
    using NSubstitute;
    using NUnit.Framework;

    [TestFixture]
    public class PanelsFrameModelTests
    {
        private PanelFacade.Factory _mockPanelFactory;
        private PanelsFrameModel _model;

        [SetUp]
        public void SetUp()
        {
            _mockPanelFactory = Substitute.For<PanelFacade.Factory>(null as Zenject.DiContainer);
            _model = new PanelsFrameModel(_mockPanelFactory);
        }

        [Test]
        public void RegisterPanelProvider_ShouldAddProvider()
        {
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(TestPanelParameters));

            _model.RegisterPanelProvider(provider);

            Assert.IsTrue(_model.HasProvider(typeof(TestPanelParameters)));
        }

        [Test]
        public void UnregisterPanelProvider_ShouldRemoveProvider()
        {
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(TestPanelParameters));
            _model.RegisterPanelProvider(provider);

            _model.UnregisterPanelProvider(provider);

            Assert.IsFalse(_model.HasProvider(typeof(TestPanelParameters)));
        }

        [Test]
        public void CreatePanel_WhenProviderExists_ShouldReturnPanel()
        {
            var provider = Substitute.For<PanelViewProvider>();
            provider.ParametersType.Returns(typeof(TestPanelParameters));
            _model.RegisterPanelProvider(provider);

            var parameters = new TestPanelParameters();
            var expectedPanel = Substitute.For<PanelFacade>(null as PanelCreateConfig, null as PanelPresenter);
            _mockPanelFactory.Create(Arg.Any<PanelCreateConfig>()).Returns(expectedPanel);

            var result = _model.CreatePanel(parameters);

            Assert.AreEqual(expectedPanel, result);
            _mockPanelFactory.Received(1).Create(Arg.Is<PanelCreateConfig>(c => c.Parameters == parameters && c.ViewProvider == provider));
        }

        [Test]
        public void CreatePanel_WhenProviderDoesNotExist_ShouldReturnNull()
        {
            var parameters = new TestPanelParameters();
            var result = _model.CreatePanel(parameters);

            Assert.IsNull(result);
            _mockPanelFactory.DidNotReceive().Create(Arg.Any<PanelCreateConfig>());
        }

        [Test]
        public void TryGetCurrentPanel_WhenNoPanelSet_ShouldReturnFalse()
        {
            var result = _model.TryGetCurrentPanel(out var panel);

            Assert.IsFalse(result);
            Assert.IsNull(panel);
        }

        [Test]
        public void SetCurrentPanel_ShouldUpdateCurrentPanel()
        {
            var panel = Substitute.For<PanelFacade>(null as PanelCreateConfig, null as PanelPresenter);

            _model.SetCurrentPanel(panel);

            var result = _model.TryGetCurrentPanel(out var currentPanel);
            Assert.IsTrue(result);
            Assert.AreEqual(panel, currentPanel);
        }

        [Test]
        public void HistoryOperations_ShouldWorkCorrectly()
        {
            var entry1 = new PanelHistoryEntry(new TestPanelParameters());
            var entry2 = new PanelHistoryEntry(new TestPanelParameters());

            Assert.IsTrue(_model.IsHistoryEmpty());
            Assert.IsFalse(_model.IsHistoryNotEmpty());

            _model.PushHistory(entry1);
            Assert.IsFalse(_model.IsHistoryEmpty());
            Assert.IsTrue(_model.IsHistoryNotEmpty());

            _model.PushHistory(entry2);
            Assert.AreEqual(entry2, _model.PopHistory());
            Assert.AreEqual(entry1, _model.PopHistory());
            Assert.IsTrue(_model.IsHistoryEmpty());
        }

        [Test]
        public void QueueOperations_ShouldWorkCorrectly()
        {
            var entry1 = new PanelHistoryEntry(new TestPanelParameters());
            var entry2 = new PanelHistoryEntry(new TestPanelParameters());

            Assert.IsTrue(_model.IsQueueEmpty());
            Assert.IsFalse(_model.IsQueueNotEmpty());

            _model.Enqueue(entry1);
            Assert.IsFalse(_model.IsQueueEmpty());
            Assert.IsTrue(_model.IsQueueNotEmpty());

            _model.Enqueue(entry2);
            Assert.AreEqual(entry1, _model.Dequeue());
            Assert.AreEqual(entry2, _model.DequeuePanel());
            Assert.IsTrue(_model.IsQueueEmpty());
        }

        private class TestPanelParameters : PanelParameters
        {
            public TestPanelParameters() : base(null) { }
        }
    }
}