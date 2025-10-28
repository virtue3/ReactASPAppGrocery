# Grocery App
This is a code repository showing a react app with a .net core backend and sqlite database.

The "consumer" side of the frontend is rendered with asp.net MVC (because SEO) and the "admin" side is rendered with react.

The backend is build with asp.net core and the frontend is build with vite and react.

The database is build with sqlite for portability (so you can just run the project)

I've styled things with bootstrap because I generally like component ui frameworks/libraries and I believe y'all use it. 

I spent the majority of my time on the project (about 5hrs) on the backend and learning asp.net (I had never used it before).  This was for my benefit to see how much of my web development skills translate (quite a bit).

## Ai Usage

I used windsurf / claude to help me figure out how to do things in the asp.net stack and translate my general knowledge of my current stack (nodejs) to the asp.net stack. 

I used AI to fill in a lot of boiler plate code as well.

The frontend code was done pretty quickly with AI just to get things working and verified

## Installation

 this will require node for windows and .net 8.0 (I'm assuming you are good to go on .net)

 https://learn.microsoft.com/en-us/windows/dev-environment/javascript/nodejs-on-windows

 ``` bash
    # go to the client directory
    cd ReactASPAppGrocery\reactaspappgrocery.client

    # install node
    nvm install 24
    nvm use 24

    # install dependencies
    npm install
 ```

 Everything else should just work of hitting start in visual studio once you load the .sln file



## Frontend

I'm utilizing nswag to autogenerate api types from the swagger service.  This is to maintain some form of sanity with the frontend code. 

example: 
```bash 
# make sure backend is running
npm run generate-api
```

The generated api types will be in the [generated-api.ts](reactaspappgrocery.client/src/api/generated-api.ts) file.

## Backend

The controllers have booth MVC and API versions of the same action to support both views.  We utilize a service layer to separate the business logic from the controllers.

This is so the frontend can utilize server side rendering for the consumer side (SEO, etc) and the API for the admin side.



## Nice to haves but left out because of scope
1. Testing / Unit Tests - I really do love unit tests and I would have liked to explore that.
2. Ui/UX - it's super super basic and I barely spent any time designing anything.  It shows.  Please don't judge my UX design :) - it's been a while since I touched bootstrap
3. I'm not entirely sure that making the admin side it's own react frontend was worth it - I just wanted to see if I could. 
4. For having a more CRUD centered product like what you support I imagine sticking to the MVC views in general is quite adequeate.  Especially for the consumer side. 
5. I will include a video of the app running in case you want to see it in action without installing node.