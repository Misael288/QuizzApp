namespace QuizApp.Models
{
    internal class BancoDePreguntas
    {
        private List<Pregunta> _preguntas;
        private int _indicePreguntaActual;


        public BancoDePreguntas()
        {//Creacion de la listas 
            _preguntas= new List<Pregunta>();
           //Método para cargar la pregunta
            CargarPreguntas();
            // indice 
            _indicePreguntaActual= 0;
            
        }

        //Metodo para obtener la preguntas
        public Pregunta GetPrimeraPregunta()
        { 
           _indicePreguntaActual = 0;
            return _preguntas[_indicePreguntaActual];
        }


        public Pregunta GetSiguientePregunta()
        { 
            //Estructura de conteo cantidad de preguntas no pasa del limite
            if(_indicePreguntaActual <_preguntas.Count - 1)
            {
                _indicePreguntaActual++;
            }
            //si es igual a al limite la vuelve a la cero
            else
            {
                _indicePreguntaActual = 0;
            }
            //regresa al la primera pregunta
            return _preguntas[_indicePreguntaActual];


        }

        public Pregunta GetPreguntaAnterior()
          
        {   
            //Compara si esta en la es la ultima y la si es asi la decrese el indice
            if (_indicePreguntaActual > 0)
            {
                _indicePreguntaActual--;

            }
            //Si no resta a la indice 1 para que este la pregunta
            else {

                _indicePreguntaActual = _indicePreguntaActual -1;
            }
            //regresa al indice de cualquier pregunta
            return _preguntas[_indicePreguntaActual];
        }





        //Colección de preguntas 
        private void CargarPreguntas()
        {
            _preguntas.Add(new Pregunta
            { 
             Texto = "¿La peninsula de Yucatán esta al Norte de México",
             RepuestoEsCierto = false,
             });

            _preguntas.Add(new Pregunta
            {
                Texto = "¿El oceáno Atlantico es el oceáno más grande del mundo?",
                RepuestoEsCierto = false,
            });

            _preguntas.Add(new Pregunta
            {
                Texto = "¿Grabriel Garcia Marquez escribio cien años de soledad?",
                RepuestoEsCierto = true,
            });
        }


    }
}
