# Fightkeep LLM Advice Generator

## What is this?

This is a small, simple, and not serious at all project intended to be me just practicing both developing a nice API in C#/.NET but also working and playing with AI ( both in the sense of like microsoft co-pilot and also the code uses AI when running).

![Lets Rock!](./Screenshots/ss_0f29aebacb81b972782382dbf4c0079f0d37b330.jpg)


In my spare time, I like to play fighting games, and the current one I'll be playing is Guilty Gear Strive. There's a sister project to this one i built where i store losses with some details into AWS. This API takes those losses, transforms them into a CSV, and then sends them to be analyzed by AI. 

### As of 4/16/26

As of 4/16 we have acheived success! It has parsed my losses and provided constructive feedback

![Oh boy](./Screenshots/LLMSuccess.png)

From here I plan to try and provide better details in my loss reporting and then try again later, and also implement a endpoint that allows me to choose specific characters, and then if I have time or will, to implement where i can try with different AI models


## Data Model:

`fightResult:
{
"player1" : string,
"player2" : string,
"howBadDidILose" : string,
"reasonIlost" : string,
"secondReasonILost" : string,
"fightTIme" : Instant
}`


## Endpoints:

* root : /api/
* get / - pull all my losses and analyze and provide advice
* get /{character-name} - retrieve all losses with character-name and then provide advice ( future state )

## Tech Stack:

### Development:
* Visual Studio
* Google Gemini
* Microsoft copilot

### Backend: 
* C# - 
* .NET - 
* Google Gemini - 
* AWS SDK - 



### Test harness:
* Postman



## Author:
Christopher Blanchard
Christopher.blanchard12@gmail.com
4328132634

 