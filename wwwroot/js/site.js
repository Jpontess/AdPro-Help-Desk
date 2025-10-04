//Atualizar a hora dinamicamente 
const atualizar_Hora = () => {
    let agora = new Date()

    let horas = agora.getHours().toString().padStart(2, '0')
    let min = agora.getMinutes().toString().padStart(2, '0')

    document.getElementById("horas").innerHTML = `Horas: ${horas}: ${min}`


    let dia = agora.getDay().toString().padStart(2, '0')
    let mes = (agora.getMonth() + 1).toString().padStart(2, '0')
    let ano = agora.getFullYear()

    document.getElementById("data").innerHTML = `Data: ${dia}/${mes}/${ano}`

    setInterval(atualizar_Hora, 6000)
}
atualizar_Hora()

