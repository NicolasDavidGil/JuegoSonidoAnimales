namespace Vista
{
    public static class Interactor
    {
        public static async Task EsperaLoadAsync()
        {
            await Task.Delay(3000);
        }

        public static void MostrarCargando(Form aux)
        {
            aux.Show();
        }

        public static void OcultarCargando(Form aux)
        {
            if (aux != null)
            {
                aux.Close();
                aux.Dispose();
            }
        }
    }
}
