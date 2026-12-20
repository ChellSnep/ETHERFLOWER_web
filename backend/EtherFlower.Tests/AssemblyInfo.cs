// Testy API ustawiają zmienne środowiskowe (connection string itp.) i uruchamiają prawdziwą aplikację,
// więc klasy testowe wykonujemy kolejno. Równoległość w obrębie jednego testu (np. dwa jednoczesne zamówienia) zostaje.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
