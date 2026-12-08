





interface IAnimal{
    public string  dajGłos()  ;
}


class Dog : IAnimal {
    public string dajGłos() => "hau" ;
}

class Zoo {
    public List<IAnimal> animals = new() ;
}




