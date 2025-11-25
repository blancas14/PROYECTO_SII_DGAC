$(function () {
    
    cargarDatos();

    $("#btnBuscar").click(function () {
        
        cargarDatos();

    });

    


});

function cargarDatos()
{
    $("#listViewRevision").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                url: "/FDP/ListarFDP",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return {
                    Id_Fdp: $('#XID_FDP').val(),
                    Descripcion: $('#DESCRIPCION').val(),
                    Flg_Conforme: $('#FLG_CONFORME').val(),
                    page: options.page,
                    pageSize: options.pageSize
                };
            },
            model: {
                fields: {
                    ASSUME: { type: "string" },
                    RECIEVED: { type: "string" }
                }
            }
        },
        schema: {
            data: "l_Datos",
            total: "TotalVirtual"
        },        
        pageSize: 1,
        serverPaging: true
    });

    $("#pagerBusqueda").kendoPager({
        dataSource: dataSource
    });

    $("#listViewRevision").kendoListView({
        dataSource: dataSource,
        template: kendo.template($("#template").html())
    });


    


}

function agregarFila(boton) {
    console.log(boton);
    
    var filaActual = boton.closest('tr'); // Obtener el elemento <tr> más cercano

    // Crear una nueva fila con campos de entrada
    var nuevaFila = document.createElement("tr");
    nuevaFila.classList.add("recorrerfila");
    nuevaFila.innerHTML = "<td><input type='text' maxlength='50' class='form-control custom-input' value='' /></td>" +
            "<td><input type='text' maxlength='10' class='form-control custom-input' value='' /></td>" +
            "<td><input type='text' maxlength='10' class='form-control custom-input' value='' /></td>" +
            "<td><button class='btn btn-primary' onclick='agregarFila(this)'><i class='fa fa-plus'></i> Agregar Fila</button>" +
            "<button class='btn btn-danger' onclick='eliminarFila(this)'><i class='fa fa-trash-o'></i> Eliminar Fila</button></td>";
        

    // Insertar la nueva fila después de la fila actual
    filaActual.parentNode.insertBefore(nuevaFila, filaActual.nextSibling);
   
}

function eliminarFila(boton) {
    var filaAEliminar = boton.closest('tr'); // Obtener el elemento <tr> más cercano
    filaAEliminar.remove(); // Eliminar la fila
}



function validaResultado() {

    var idDatosFDP = $("#tblResultado").attr("identificador");
    var errores = "";

    var fdpFinalArray = [];
    $("#tblResultado tr.recorrerfila").each(function (index, element) {
        
        var sectorTransfer = $(element).find("input:eq(0)").val();
        var fechaTransfer = $(element).find("input:eq(1)").val();
        var numeroHora = $(element).find("input:eq(2)").val();

        if (sectorTransfer.trim() === '' || fechaTransfer.trim() === '' || numeroHora.trim() === '') {
            errores += "Todos los campos deben estar completos en la fila " + (index + 1) + "\n";
        } else {            
            var fechaValida = isValidDate(fechaTransfer);
            if (fechaValida !== "") {
                errores += fechaValida + " en la fila " + (index + 1) + "\n";
            } else if (!isValidNumber(numeroHora)) {
                errores += "El campo número hora debe contener solo números en la fila " + (index + 1) + "\n";
            } else {
                var fdpFinalItem = {
                    SECTOR_TRANSFER: sectorTransfer,
                    FECHA_TRANSFER: fechaTransfer,
                    NUMERO_HORA: numeroHora
                };
                fdpFinalArray.push(fdpFinalItem);
            }
        }

        

    });
    console.log(errores);

    if (errores !== "") {        
        bootbox.alert(errores);
        return; 
    }
    
    var T_GENM_DATOS_FDP = {
        ID_DATOS_FDP: idDatosFDP,
        l_T_GEND_FDP_FINAL: fdpFinalArray
    };

    $.ajax({
        datatype: 'json',
        url: '/FDP/SaveResultado',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            objT_GENM_DATOS_FDP: T_GENM_DATOS_FDP
        }),
        beforeSend: function () {
            bloquoteObject()
        },
        success: function (data) {
            if (!data.rpta) {
                bootbox.alert(data.errores);
            } else {
                url = '/FDP/VisualizarFDP?Index=' + $("#XID_FDP").val();
                window.location = url;
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
        return datoflag;
    });
    
}

function isValidNumber(value) {
    var pattern = /^\d+$/;
    return pattern.test(value);
}

function isValidDate(dateString) {
    // Función para validar una fecha en el formato dd/mm/yyyy

    // Verificar el formato de la fecha (dd/mm/yyyy)
    var pattern = /^(\d{2})\/(\d{2})\/(\d{4})$/;
    if (!pattern.test(dateString)) {
        return "El formato de fecha no es válido";
    }

    // Obtener los componentes de la fecha
    var parts = dateString.split('/');
    var day = parseInt(parts[0], 10);
    var month = parseInt(parts[1], 10);
    var year = parseInt(parts[2], 10);

    // Validar que el año sea mayor a 1900 y no mayor que el año actual
    var currentDate = new Date();
    var currentYear = currentDate.getFullYear();
    if (year < 1900 || year > currentYear) {
        return "El año debe estar entre 1900 y el año actual";
    }

    // Validar el rango del mes y el día
    if (month < 1 || month > 12 || day < 1 || day > 31) {
        return "El rango del mes debe estar entre 1 y 12 y el rango del día debe estar entre 1 y 31";
    }

    // Validar febrero en años bisiestos
    if (month === 2 && (year % 4 !== 0 || (year % 100 === 0 && year % 400 !== 0)) && day > 28) {
        return "Febrero en años no bisiestos no puede tener más de 28 días";
    }

    // Validar meses con 30 días
    if ((month === 4 || month === 6 || month === 9 || month === 11) && day > 30) {
        return "El mes no puede tener más de 30 días";
    }

    // Validar que la fecha no sea mayor a la fecha actual
    var inputDate = new Date(year, month - 1, day); // El mes en JavaScript es de 0 a 11
    if (inputDate > currentDate) {
        return "La fecha no puede ser mayor a la fecha actual";
    }

    return ""; // Retorna una cadena vacía si la fecha es válida
}


function validaExclusion() {

    var idDatosFDP = $("#tblResultado").attr("identificador");

    var T_GENM_DATOS_FDP = {
        ID_DATOS_FDP: idDatosFDP
    };
    
    $.ajax({
        datatype: 'json',
        url: '/FDP/SaveExclusion',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            objT_GENM_DATOS_FDP: T_GENM_DATOS_FDP
        }),
        beforeSend: function () {
            bloquoteObject()
        },
        success: function (data) {
            if (!data.rpta) {
                bootbox.alert(data.errores);
            } else {
                url = '/FDP/VisualizarFDP?Index=' + $("#XID_FDP").val();
                window.location = url;
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
        return datoflag;
    });

}