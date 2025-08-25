    
class Medico
//Quando utilizado grupo/class/tipo eu não preciso mais utilizar "static";
//Um grupo pode ser tratada como uma varíavel, permitindo utillizar em outra janela (Utilizado no program).
//A classe é definida como um agrupamento de objetos que representam o mesmo comportamento.
//Quando um grupo/class/função é criado, chamamos de abstração. Abstração é um principio de esconder complexidade e disponibilizar uma interface facil para manusear a complexidade.

{
    
    
    public Boolean VerificarFebre(double temperatura)
    {
        if (temperatura >= 37)
            return true;
        else
            return false;
    }
    
}