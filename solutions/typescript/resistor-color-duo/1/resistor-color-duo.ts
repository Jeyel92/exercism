export function decodedValue(colors:string[] ) {
console.log(colors,colorsDictionary[colors[0]],colorsDictionary[colors[1]])
   //return colorsDictionary[colors[0]] * Math.pow(10, 1) + colorsDictionary[colors[1]]
 return Number(`${colorsDictionary[colors[0]]}${colorsDictionary[colors[1]]}`)

  
}
const colorsDictionary: Record<string, number> ={
  "black": 0,
"brown": 1,
"red": 2,
"orange": 3,
"yellow": 4,
"green": 5,
"blue": 6,
"violet": 7,
"grey": 8,
"white": 9
}