var tabSize = window.prompt("Input n (table size is nxn): ", "10");
if(tabSize < 5 || tabSize > 20){
    tabSize = 10;
    var elem = document.getElementById("wrong-val-mess");
    elem.innerHTML = '<strong style="color: red">tabSize must be between 5 and 20. 10 chosen as default value</strong>';
}

const numArr = [];
for(let i=0; i<tabSize; i++){
    numArr[i] = Math.max(Math.floor(Math.random()*100), 1);
}

var tHeadRow = document.getElementById('mult-head');
var newHeadCell = document.createElement('th');
tHeadRow.appendChild(newHeadCell);

// is it better practice to have many well-named vars for elements in the doc, or use var elem and just replace the variable each time - is the computational expense big enough to justify less descriptive names 

for(let i=0; i<tabSize; i++){
    var newHeadCell = document.createElement('th');
    newHeadCell.innerText = numArr[i]; //do I have to use var = newHeadCell again or is this fine? potential bug
    tHeadRow.appendChild(newHeadCell);
}

const tBody = document.getElementById('mult-body')
for(let i=0; i<tabSize; i++){
    const tRow = document.createElement('tr');
    tBody.appendChild(tRow);
    
    var newHeadCell = document.createElement('th');
    newHeadCell.innerText = numArr[i];
    tRow.appendChild(newHeadCell);

    for(let j=0; j<tabSize; j++){
        var mult = numArr[i]*numArr[j];
        var newCell = document.createElement('td');
        newCell.innerText = mult;
        if(mult%3==0){
            newCell.className = 'k0';
        }
        else if(mult%3==1){
            newCell.className = 'k1';
        }
        else{
            newCell.className = 'k2';
        }
        tRow.appendChild(newCell);
    }
}