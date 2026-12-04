
-> main

=== main ===
And who might you be? #speaker: The Bread Salesman #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
+ Please... just hand over the bread. #speaker:Beep #portrait:beep_tired #layout:left #audio:beep_tired
    Wow, you seem real tired, summiting this mountain sure took a toll on you huh. #speaker: The Bread Salesman #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
    Here you go man just take it, don't worry I wont charge you this time #code:end_game  
    -> END
    
+ I'm Beep! #speaker:Beep #portrait:beep #layout:left #audio:beep
    Hi beep, my name is Jasper, what brings you all the way up here today?  #speaker: Jasper #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue  
    -> whatBringsYouHere
=== whatBringsYouHere ===
    * Im looking to get some bread hopefully. #speaker:Beep #portrait:beep #layout:left #audio:beep
        I ussually charge, but you seem like you need it. #speaker: Jasper #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue  
        Here you go... #code:end_game
        -> END
    * I felt like summiting the mountain #speaker:Beep #portrait:beep #layout:left #audio:beep
        Well you did a helluva job, it's not easy to climb this beast, took me a couple of days myself. #speaker: Jasper #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue 
        Here, how about I give you some bread, it's the least I can do. #speaker: Jasper #portrait:bread_salesman_blue #layout:right #audio:bread_salesman_blue #code:end_game  
        -> END 


    