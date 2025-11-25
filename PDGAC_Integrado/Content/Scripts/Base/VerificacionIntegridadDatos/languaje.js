
/**
 * Utilidad para cambio de idioma
 */
function languageSelect() {

	var languageSelect = document.getElementById("urlRedirect");
	var selectedText = languageSelect.options[languageSelect.selectedIndex].value;
	
	setLanguage(selectedText);
	
}


var languaje  = "";

function StartLanguage() {		
		
	
	if (languaje== "") {
		
		// look if language is pased as url parameter
		var urlquery=location.href.split("?");	
		
		if (urlquery.length >= 2 ) {
			urlterms=urlquery[1].split(",");
			if (urlterms[0] != "")  
				languaje =  urlterms[0];
					
			}
				
			
		if (languaje == "") {
			if (navigator.appName == 'Netscape')
				languaje = navigator.language;
			else
				languaje = navigator.browserLanguage;
		
			if (languaje.substring(0, 2) == 'es')
			    languaje = 'es-es';
			else
			    languaje = 'us-en';
		}
		
		setLanguage(languaje);
		
	}	

	
	
}

var mensajes = "";

function setLanguage(cual) {
	
	if (cual.length > 2) {		
		cual = cual.substring(3,5).toLowerCase();
				
	} 
	
	
	for (i=0; i<$('.hideLang').length; i++) {		
		($('.hideLang')[i]).style.display = "none"	;	
	}
	
	($('#instrucciones_'+ cual)[0]).style.display = "block";
	($('#titulo_'+ cual)[0]).style.display = "block";
	($('#divAIS_'+ cual)[0]).style.display = "block";
	($('#totResultados_'+ cual)[0]).style.display = "block";
	($('#volverCalclSHA_'+ cual)[0]).style.display = "block";
	
	
	if (cual == "es") {
	    $('#bandera')[0].src = "/Content/images/flag_ES_ES.png";
	    $('#txtbandera').html("Espa&ntilde;ol");
		mensajes = mensajes_es;
	}		
	else if (cual == "en") {
	    $('#bandera')[0].src = "/Content/images/flag_EN_GB.png";
	    $('#txtbandera').html("English");
		mensajes = mensajes_en;			
	}
				
	
	
	($('#droppable-zone-text')[0]).innerHTML  = mensajes.selfichero;
	
	
}

