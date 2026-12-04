
-> main

=== main ===
Y quien seras tu? #speaker: The Bread Salesman #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
+ Porfavor... nada mas pasame el pan. #speaker:Beep #portrait:beep_tired #layout:left #audio:beep_tired
    Wow, te ves muerto, te canzo subir la montana no? #speaker: The Bread Salesman #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
    Mira, aqui amigo ten un pan, no te preocupes, no te cobrare esta vez. #code:end_game  
    -> END
    
+ Soy beep! #speaker:Beep #portrait:beep #layout:left #audio:beep
    Hola beep, mi nombre es Juan, que te trae hasta la cima hoy?  #speaker: Juan #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue  
    -> whatBringsYouHere
=== whatBringsYouHere ===
    * Busco pan, espero y tengas. #speaker:Beep #portrait:beep #layout:left #audio:beep
        Pues normalmente cobro... pero por como te vez... #speaker: Juan #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue  
        Ten, se nota que lo necesitas... #code:end_game
        -> END
    * Me dio la gana de escalar la montana #speaker:Beep #portrait:beep #layout:left #audio:beep
        Ala pues hiciste muy buen trabajo, no es facil escalar esta bestia, me tomo varios dias a mi mismo. #speaker: Juan #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
        Mira, deja darte un poco de pan, se nota que lo necesitas y es lo menos que puedo hacer. #speaker: Juan #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue #code:end_game  
        -> END 


    