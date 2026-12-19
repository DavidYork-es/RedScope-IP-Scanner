Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Forms

Namespace RedScope
    ''' <summary>
    ''' Catálogo de siete idiomas integrado en el propio ejecutable.
    ''' No lee archivos, Registro, ni realiza conexiones de red.
    ''' Los identificadores internos permanecen estables aunque cambie la presentación.
    ''' </summary>
    Public NotInheritable Class Lang
        Private Shared ReadOnly Codes As String() = {"es", "en", "ca", "fr", "de", "it", "pt"}
        Private Shared ReadOnly Catalog As New Dictionary(Of String, String())(StringComparer.Ordinal) From {
            {"main.title", New String() {"RedScope · Escáner IPv4", "RedScope · IPv4 Scanner", "RedScope · Escàner IPv4", "RedScope · Scanner IPv4", "RedScope · IPv4-Scanner", "RedScope · Scanner IPv4", "RedScope · Scanner IPv4"}},
            {"main.subtitle", New String() {"Escáner IPv4 · inventario y diagnóstico", "IPv4 scanner · inventory and diagnostics", "Escàner IPv4 · inventari i diagnòstic", "Scanner IPv4 · inventaire et diagnostic", "IPv4-Scanner · Inventar und Diagnose", "Scanner IPv4 · inventario e diagnostica", "Scanner IPv4 · inventário e diagnóstico"}},
            {"main.public", New String() {"IP PÚBLICA", "PUBLIC IP", "IP PÚBLICA", "IP PUBLIQUE", "ÖFFENTL. IP", "IP PUBBLICO", "IP PÚBLICO"}},
            {"main.range", New String() {"RANGO IPv4", "IPv4 RANGE", "RANG IPv4", "PLAGE IPv4", "IPv4-BEREICH", "INTERVALLO IPv4", "INTERVALO IPv4"}},
            {"main.local", New String() {"Mi red", "My network", "La meva xarxa", "Mon réseau", "Mein Netz", "La mia rete", "Minha rede"}},
            {"main.start", New String() {"Iniciar", "Start", "Inicia", "Démarrer", "Starten", "Avvia", "Iniciar"}},
            {"main.pause", New String() {"Pausar", "Pause", "Pausa", "Pause", "Pause", "Pausa", "Pausar"}},
            {"main.resume", New String() {"Reanudar", "Resume", "Reprèn", "Reprendre", "Fortsetzen", "Riprendi", "Retomar"}},
            {"main.stop", New String() {"Detener", "Stop", "Atura", "Arrêter", "Stoppen", "Arresta", "Parar"}},
            {"main.ports", New String() {"Puertos", "Ports", "Ports", "Ports", "Ports", "Porte", "Portas"}},
            {"main.export", New String() {"Exportar", "Export", "Exporta", "Exporter", "Exportieren", "Esporta", "Exportar"}},
            {"main.offline", New String() {"Mostrar sin respuesta", "Show unresponsive", "Mostra sense resposta", "Afficher sans réponse", "Ohne Antwort zeigen", "Mostra senza risposta", "Mostrar sem resposta"}},
            {"main.legend", New String() {"◌ Histórico / rastro ARP", "◌ History / ARP trace", "◌ Històric / rastre ARP", "◌ Historique / trace ARP", "◌ Verlauf / ARP-Spur", "◌ Storico / traccia ARP", "◌ Histórico / rasto ARP"}},
            {"main.search", New String() {"BUSCAR", "SEARCH", "CERCA", "RECHERCHER", "SUCHE", "CERCA", "PESQUISAR"}},
            {"main.searchHint", New String() {"nombre, IP, MAC, puerto...", "name, IP, MAC, port...", "nom, IP, MAC, port...", "nom, IP, MAC, port...", "Name, IP, MAC, Port...", "nome, IP, MAC, porta...", "nome, IP, MAC, porta..."}},
            {"main.portSummary", New String() {"Puertos: {0}{1}", "Ports: {0}{1}", "Ports: {0}{1}", "Ports : {0}{1}", "Ports: {0}{1}", "Porte: {0}{1}", "Portas: {0}{1}"}},
            {"main.pingOnly", New String() {" (sólo ping)", " (ping solamente)", " (només ping)", " (ping uniquement)", " (nur Ping)", " (solo ping)", " (apenas ping)"}},
            {"main.col.state", New String() {"Estado", "Status", "Estat", "État", "Status", "Stato", "Estado"}},
            {"main.col.name", New String() {"Nombre", "Name", "Nom", "Nom", "Name", "Nome", "Nome"}},
            {"main.col.mac", New String() {"Dirección MAC", "MAC address", "Adreça MAC", "Adresse MAC", "MAC-Adresse", "Indirizzo MAC", "Endereço MAC"}},
            {"main.col.vendor", New String() {"Fabricante", "Manufacturer", "Fabricant", "Fabricant", "Hersteller", "Produttore", "Fabricante"}},
            {"main.col.latency", New String() {"Latencia", "Latency", "Latència", "Latence", "Latenz", "Latenza", "Latência"}},
            {"main.col.open", New String() {"Puertos abiertos", "Open ports", "Ports oberts", "Ports ouverts", "Offene Ports", "Porte aperte", "Portas abertas"}},
            {"main.col.last", New String() {"Última evidencia", "Last evidence", "Última evidència", "Dernière trace", "Letzter Nachweis", "Ultima evidenza", "Último indício"}},
            {"main.col.comment", New String() {"Comentario", "Comment", "Comentari", "Commentaire", "Kommentar", "Commento", "Comentário"}},
            {"main.menu.copyip", New String() {"Copiar IP", "Copy IP", "Copia IP", "Copier IP", "IP kopieren", "Copia IP", "Copiar IP"}},
            {"main.menu.copymac", New String() {"Copiar MAC", "Copy MAC", "Copia MAC", "Copier MAC", "MAC kopieren", "Copia MAC", "Copiar MAC"}},
            {"main.menu.http", New String() {"Abrir HTTP", "Open HTTP", "Obre HTTP", "Ouvrir HTTP", "HTTP öffnen", "Apri HTTP", "Abrir HTTP"}},
            {"main.menu.https", New String() {"Abrir HTTPS", "Open HTTPS", "Obre HTTPS", "Ouvrir HTTPS", "HTTPS öffnen", "Apri HTTPS", "Abrir HTTPS"}},
            {"main.menu.share", New String() {"Abrir carpeta compartida", "Open shared folder", "Obre carpeta compartida", "Ouvrir dossier partagé", "Freigabe öffnen", "Apri cartella condivisa", "Abrir pasta partilhada"}},
            {"main.menu.rdp", New String() {"Conectar por RDP", "Connect via RDP", "Connecta per RDP", "Connexion RDP", "RDP-Verbindung", "Connetti via RDP", "Ligar por RDP"}},
            {"main.menu.ping", New String() {"Ping continuo", "Continuous ping", "Ping continu", "Ping continu", "Dauer-Ping", "Ping continuo", "Ping contínuo"}},
            {"main.tip.range", New String() {"Formatos: IP única · rango completo · 192.168.1.1-254 · CIDR /24 · listas separadas por ;", "Formats: single IP · full range · 192.168.1.1-254 · CIDR /24 · lists separated by ;", "Formats: IP única · rang complet · 192.168.1.1-254 · CIDR /24 · llistes separades per ;", "Formats : IP unique · plage complète · 192.168.1.1-254 · CIDR /24 · listes séparées par ;", "Formate: Einzel-IP · Bereich · 192.168.1.1-254 · CIDR /24 · Listen durch ; getrennt", "Formati: IP singolo · intervallo · 192.168.1.1-254 · CIDR /24 · liste separate da ;", "Formatos: IP único · intervalo · 192.168.1.1-254 · CIDR /24 · listas separadas por ;"}},
            {"main.tip.local", New String() {"Muestra todas las interfaces IPv4 y permite elegir un rango", "Show all IPv4 interfaces and choose a range", "Mostra totes les interfícies IPv4 i tria un rang", "Affiche les interfaces IPv4 et permet de choisir une plage", "Alle IPv4-Schnittstellen anzeigen und Bereich wählen", "Mostra tutte le interfacce IPv4 e scegli un intervallo", "Mostra interfaces IPv4 e permite escolher um intervalo"}},
            {"main.tip.public", New String() {"Consulta y muestra la IP pública sólo bajo demanda", "Look up and display the public IP only on demand", "Consulta i mostra la IP pública només a petició", "Consulter et afficher l’IP publique sur demande", "Öffentliche IP nur auf Anfrage abrufen", "Consulta l’IP pubblico solo su richiesta", "Consulta o IP público apenas a pedido"}},
            {"main.tip.start", New String() {"Iniciar un nuevo barrido (F5)", "Start a new scan (F5)", "Inicia una exploració (F5)", "Lancer un nouveau balayage (F5)", "Neuen Scan starten (F5)", "Avvia una nuova scansione (F5)", "Iniciar nova análise (F5)"}},
            {"main.tip.pause", New String() {"Pausar o reanudar la asignación de nuevas IP (F6)", "Pause or resume assignment of new IPs (F6)", "Pausa o reprèn l’assignació de noves IP (F6)", "Suspendre ou reprendre les nouvelles IP (F6)", "Neue IP-Zuweisung pausieren/fortsetzen (F6)", "Sospendi o riprendi nuove IP (F6)", "Pausar ou retomar novos IPs (F6)"}},
            {"main.tip.stop", New String() {"Cancelar el barrido actual (Esc)", "Cancel the current scan (Esc)", "Cancel·la l’exploració (Esc)", "Annuler le balayage (Échap)", "Laufenden Scan abbrechen (Esc)", "Annulla la scansione (Esc)", "Cancelar a análise atual (Esc)"}},
            {"main.tip.ports", New String() {"Elegir servicios TCP, timeouts y concurrencia", "Choose TCP services, timeouts and concurrency", "Tria serveis TCP, temps d’espera i concurrència", "Choisir services TCP, délais et simultanéité", "TCP-Dienste, Zeitlimits und Parallelität wählen", "Scegli servizi TCP, timeout e parallelismo", "Escolher serviços TCP, limites e concorrência"}},
            {"main.tip.export", New String() {"Exportar las filas visibles a CSV UTF-8", "Export visible rows as UTF-8 CSV", "Exporta les files visibles a CSV UTF-8", "Exporter les lignes visibles en CSV UTF-8", "Sichtbare Zeilen als UTF-8-CSV exportieren", "Esporta righe visibili in CSV UTF-8", "Exportar linhas visíveis em CSV UTF-8"}},
            {"main.tip.search", New String() {"Filtra todas las columnas visibles", "Filter all visible columns", "Filtra totes les columnes visibles", "Filtrer les colonnes visibles", "Alle sichtbaren Spalten filtern", "Filtra tutte le colonne visibili", "Filtrar todas as colunas visíveis"}},
            {"main.tip.arp", New String() {"Las filas grises proceden únicamente de la caché ARP actual de Windows", "Gray rows come only from the current Windows ARP cache", "Les files grises provenen de la memòria ARP actual de Windows", "Les lignes grises proviennent du cache ARP actuel de Windows", "Graue Zeilen stammen nur aus dem aktuellen Windows-ARP-Cache", "Le righe grigie provengono dalla cache ARP di Windows", "As linhas cinzentas vêm apenas da cache ARP atual do Windows"}},
            {"main.tip.language", New String() {"Cambiar idioma (sólo esta sesión)", "Switch language (this session only)", "Canvia d’idioma (només aquesta sessió)", "Changer la langue (cette session uniquement)", "Sprache wechseln (nur diese Sitzung)", "Cambia lingua (solo questa sessione)", "Mudar idioma (apenas esta sessão)"}},
            {"status.ready", New String() {"Preparado", "Ready", "Preparat", "Prêt", "Bereit", "Pronto", "Pronto"}},
            {"status.preparing", New String() {"Preparando {0} direcciones...", "Preparing {0} addresses...", "Preparant {0} adreces...", "Préparation de {0} adresses...", "Bereite {0} Adressen vor...", "Preparazione di {0} indirizzi...", "Preparando {0} endereços..."}},
            {"status.done", New String() {"Escaneo completado · {0} rastros ARP", "Scan complete · {0} ARP traces", "Exploració completada · {0} rastres ARP", "Analyse terminée · {0} traces ARP", "Scan abgeschlossen · {0} ARP-Spuren", "Scansione completata · {0} tracce ARP", "Análise concluída · {0} rastos ARP"}},
            {"status.cancelled", New String() {"Escaneo detenido por el usuario", "Scan stopped by user", "Exploració aturada per l’usuari", "Analyse arrêtée par l’utilisateur", "Scan vom Benutzer gestoppt", "Scansione fermata dall’utente", "Análise parada pelo utilizador"}},
            {"status.error", New String() {"Error durante el escaneo", "Error during scan", "Error durant l’exploració", "Erreur pendant l’analyse", "Fehler während des Scans", "Errore durante la scansione", "Erro durante a análise"}},
            {"status.scanning", New String() {"Explorando {0} · {1}/{2}", "Scanning {0} · {1}/{2}", "Explorant {0} · {1}/{2}", "Analyse de {0} · {1}/{2}", "Scanne {0} · {1}/{2}", "Scansione {0} · {1}/{2}", "Analisando {0} · {1}/{2}"}},
            {"status.paused", New String() {"Escaneo pausado", "Scan paused", "Exploració en pausa", "Analyse en pause", "Scan pausiert", "Scansione in pausa", "Análise pausada"}},
            {"status.resuming", New String() {"Reanudando escaneo...", "Resuming scan...", "Reprenent exploració...", "Reprise de l’analyse...", "Scan wird fortgesetzt...", "Ripresa della scansione...", "A retomar análise..."}},
            {"status.stopping", New String() {"Deteniendo...", "Stopping...", "Aturant...", "Arrêt en cours...", "Wird gestoppt...", "Arresto in corso...", "A parar..."}},
            {"status.closing", New String() {"Finalizando sondas antes de cerrar...", "Finishing probes before closing...", "Acabant les sondes abans de tancar...", "Fin des sondes avant fermeture...", "Beende Prüfungen vor dem Schließen...", "Completamento sonde prima di chiudere...", "A terminar sondas antes de fechar..."}},
            {"status.csv", New String() {"CSV exportado: {0}", "CSV exported: {0}", "CSV exportat: {0}", "CSV exporté : {0}", "CSV exportiert: {0}", "CSV esportato: {0}", "CSV exportado: {0}"}},
            {"status.arp", New String() {"Rastro ARP", "ARP trace", "Rastre ARP", "Trace ARP", "ARP-Spur", "Traccia ARP", "Rasto ARP"}},
            {"status.history", New String() {"Histórico", "History", "Històric", "Historique", "Verlauf", "Storico", "Histórico"}},
            {"status.online", New String() {"Activo", "Active", "Actiu", "Actif", "Aktiv", "Attivo", "Ativo"}},
            {"status.onlineTcp", New String() {"Activo (TCP)", "Active (TCP)", "Actiu (TCP)", "Actif (TCP)", "Aktiv (TCP)", "Attivo (TCP)", "Ativo (TCP)"}},
            {"status.offline", New String() {"Sin respuesta", "No response", "Sense resposta", "Sans réponse", "Keine Antwort", "Nessuna risposta", "Sem resposta"}},
            {"status.arpCurrent", New String() {"Caché ARP actual", "Current ARP cache", "Memòria ARP actual", "Cache ARP actuel", "Aktueller ARP-Cache", "Cache ARP attuale", "Cache ARP atual"}},
            {"counter.zero", New String() {"0 activos · 0 sin respuesta", "0 active · 0 no response", "0 actius · 0 sense resposta", "0 actifs · 0 sans réponse", "0 aktiv · 0 ohne Antwort", "0 attivi · 0 senza risposta", "0 ativos · 0 sem resposta"}},
            {"counter.progress", New String() {"{0} activos · {1} sin respuesta", "{0} active · {1} no response", "{0} actius · {1} sense resposta", "{0} actifs · {1} sans réponse", "{0} aktiv · {1} ohne Antwort", "{0} attivi · {1} senza risposta", "{0} ativos · {1} sem resposta"}},
            {"counter.done", New String() {"{0} activos · {1} rastros ARP · {2} sin rastro", "{0} active · {1} ARP traces · {2} without trace", "{0} actius · {1} rastres ARP · {2} sense rastre", "{0} actifs · {1} traces ARP · {2} sans trace", "{0} aktiv · {1} ARP-Spuren · {2} ohne Spur", "{0} attivi · {1} tracce ARP · {2} senza traccia", "{0} ativos · {1} rastos ARP · {2} sem rasto"}},
            {"msg.range", New String() {"Rango IPv4", "IPv4 range", "Rang IPv4", "Plage IPv4", "IPv4-Bereich", "Intervallo IPv4", "Intervalo IPv4"}},
            {"msg.intenseTitle", New String() {"Barrido intensivo", "Intensive scan", "Exploració intensiva", "Analyse intensive", "Intensiver Scan", "Scansione intensiva", "Análise intensiva"}},
            {"msg.intensive", New String() {"Este barrido puede realizar hasta {0} conexiones TCP ({1} IP × {2} puertos)." & Environment.NewLine & "" & Environment.NewLine & "Las herramientas de seguridad corporativa pueden identificarlo como un escaneo intensivo." & Environment.NewLine & "Continúa únicamente si la red está autorizada.", "This scan may make up to {0} TCP connections ({1} IPs × {2} ports)." & Environment.NewLine & "" & Environment.NewLine & "Corporate security tools may flag it as intensive scanning." & Environment.NewLine & "Continue only if the network is authorized.", "Aquesta exploració pot fer fins a {0} connexions TCP ({1} IP × {2} ports)." & Environment.NewLine & "" & Environment.NewLine & "Les eines de seguretat poden identificar-la com a intensiva." & Environment.NewLine & "Continua només si tens autorització.", "Cette analyse peut effectuer {0} connexions TCP ({1} IP × {2} ports)." & Environment.NewLine & "" & Environment.NewLine & "Les outils de sécurité peuvent la signaler comme intensive." & Environment.NewLine & "Continuez uniquement sur un réseau autorisé.", "Dieser Scan kann bis zu {0} TCP-Verbindungen aufbauen ({1} IPs × {2} Ports)." & Environment.NewLine & "" & Environment.NewLine & "Sicherheitssoftware kann dies als intensiven Scan erkennen." & Environment.NewLine & "Nur mit Netzwerkberechtigung fortfahren.", "Questa scansione può aprire fino a {0} connessioni TCP ({1} IP × {2} porte)." & Environment.NewLine & "" & Environment.NewLine & "Gli strumenti di sicurezza possono segnalarla come intensiva." & Environment.NewLine & "Continua solo su reti autorizzate.", "Esta análise pode criar até {0} ligações TCP ({1} IPs × {2} portas)." & Environment.NewLine & "" & Environment.NewLine & "As ferramentas de segurança podem considerá-la intensiva." & Environment.NewLine & "Continue apenas em redes autorizadas."}},
            {"msg.scanFailed", New String() {"No se pudo completar el escaneo:" & Environment.NewLine & "{0}", "Could not complete the scan:" & Environment.NewLine & "{0}", "No s’ha pogut completar l’exploració:" & Environment.NewLine & "{0}", "Impossible de terminer l’analyse :" & Environment.NewLine & "{0}", "Scan konnte nicht abgeschlossen werden:" & Environment.NewLine & "{0}", "Impossibile completare la scansione:" & Environment.NewLine & "{0}", "Não foi possível concluir a análise:" & Environment.NewLine & "{0}"}},
            {"msg.noIpv4", New String() {"Windows no ha proporcionado ninguna dirección IPv4 configurada.", "Windows returned no configured IPv4 address.", "Windows no ha proporcionat cap adreça IPv4 configurada.", "Windows n’a renvoyé aucune adresse IPv4 configurée.", "Windows meldet keine konfigurierte IPv4-Adresse.", "Windows non ha fornito indirizzi IPv4 configurati.", "O Windows não forneceu endereços IPv4 configurados."}},
            {"msg.localNetworks", New String() {"Redes locales", "Local networks", "Xarxes locals", "Réseaux locaux", "Lokale Netzwerke", "Reti locali", "Redes locais"}},
            {"msg.openFailed", New String() {"Windows no pudo abrir el recurso:" & Environment.NewLine & "{0}", "Windows could not open the resource:" & Environment.NewLine & "{0}", "Windows no ha pogut obrir el recurs:" & Environment.NewLine & "{0}", "Windows n’a pas pu ouvrir la ressource :" & Environment.NewLine & "{0}", "Windows konnte die Ressource nicht öffnen:" & Environment.NewLine & "{0}", "Windows non è riuscito ad aprire la risorsa:" & Environment.NewLine & "{0}", "O Windows não conseguiu abrir o recurso:" & Environment.NewLine & "{0}"}},
            {"msg.openTitle", New String() {"Abrir recurso", "Open resource", "Obre recurs", "Ouvrir la ressource", "Ressource öffnen", "Apri risorsa", "Abrir recurso"}},
            {"msg.noCsv", New String() {"No hay resultados visibles para exportar.", "There are no visible results to export.", "No hi ha resultats visibles per exportar.", "Aucun résultat visible à exporter.", "Keine sichtbaren Ergebnisse zum Exportieren.", "Nessun risultato visibile da esportare.", "Não há resultados visíveis para exportar."}},
            {"msg.csvTitle", New String() {"Exportar CSV", "Export CSV", "Exporta CSV", "Exporter CSV", "CSV exportieren", "Esporta CSV", "Exportar CSV"}},
            {"msg.csvDlg", New String() {"Exportar resultados", "Export results", "Exporta resultats", "Exporter les résultats", "Ergebnisse exportieren", "Esporta risultati", "Exportar resultados"}},
            {"msg.csvFilter", New String() {"Archivo CSV (*.csv)|*.csv", "CSV file (*.csv)|*.csv", "Fitxer CSV (*.csv)|*.csv", "Fichier CSV (*.csv)|*.csv", "CSV-Datei (*.csv)|*.csv", "File CSV (*.csv)|*.csv", "Ficheiro CSV (*.csv)|*.csv"}},
            {"msg.csvFailed", New String() {"No se pudo crear el CSV:" & Environment.NewLine & "{0}", "Could not create CSV:" & Environment.NewLine & "{0}", "No s’ha pogut crear el CSV:" & Environment.NewLine & "{0}", "Impossible de créer le CSV :" & Environment.NewLine & "{0}", "CSV konnte nicht erstellt werden:" & Environment.NewLine & "{0}", "Impossibile creare il CSV:" & Environment.NewLine & "{0}", "Não foi possível criar o CSV:" & Environment.NewLine & "{0}"}},
            {"msg.appRunning", New String() {"RedScope ya está abierto.", "RedScope is already running.", "RedScope ja està obert.", "RedScope est déjà ouvert.", "RedScope läuft bereits.", "RedScope è già aperto.", "O RedScope já está aberto."}},
            {"msg.appException", New String() {"Se ha producido un error inesperado:" & Environment.NewLine & "{0}", "An unexpected error occurred:" & Environment.NewLine & "{0}", "S’ha produït un error inesperat:" & Environment.NewLine & "{0}", "Une erreur inattendue s’est produite :" & Environment.NewLine & "{0}", "Ein unerwarteter Fehler ist aufgetreten:" & Environment.NewLine & "{0}", "Si è verificato un errore imprevisto:" & Environment.NewLine & "{0}", "Ocorreu um erro inesperado:" & Environment.NewLine & "{0}"}},
            {"ports.window", New String() {"Puertos y rendimiento", "Ports and performance", "Ports i rendiment", "Ports et performances", "Ports und Leistung", "Porte e prestazioni", "Portas e desempenho"}},
            {"ports.title", New String() {"PUERTOS Y RENDIMIENTO", "PORTS AND PERFORMANCE", "PORTS I RENDIMENT", "PORTS ET PERFORMANCES", "PORTS UND LEISTUNG", "PORTE E PRESTAZIONI", "PORTAS E DESEMPENHO"}},
            {"ports.subtitle", New String() {"Selecciona sólo lo necesario. Los cambios duran únicamente esta sesión.", "Select only what you need. Changes last for this session only.", "Tria només el necessari. Els canvis duren només aquesta sessió.", "Sélectionnez le nécessaire. Modifications limitées à cette session.", "Nur das Nötige wählen. Änderungen gelten nur für diese Sitzung.", "Seleziona solo ciò che serve. Modifiche valide per questa sessione.", "Selecione apenas o necessário. Alterações só nesta sessão."}},
            {"ports.profiles", New String() {"PERFILES RÁPIDOS", "QUICK PROFILES", "PERFILS RÀPIDS", "PROFILS RAPIDES", "SCHNELLPROFILE", "PROFILI RAPIDI", "PERFIS RÁPIDOS"}},
            {"ports.basic", New String() {"Básico", "Basic", "Bàsic", "Basique", "Basis", "Base", "Básico"}},
            {"ports.web", New String() {"Web + remoto", "Web + remote", "Web + remot", "Web + distant", "Web + Remote", "Web + remoto", "Web + remoto"}},
            {"ports.industrial", New String() {"Industrial", "Industrial", "Industrial", "Industriel", "Industrie", "Industriale", "Industrial"}},
            {"ports.all", New String() {"Todos", "All", "Tots", "Tous", "Alle", "Tutti", "Todos"}},
            {"ports.none", New String() {"Ninguno", "None", "Cap", "Aucun", "Keine", "Nessuno", "Nenhum"}},
            {"ports.services", New String() {"SERVICIOS TCP", "TCP SERVICES", "SERVEIS TCP", "SERVICES TCP", "TCP-DIENSTE", "SERVIZI TCP", "SERVIÇOS TCP"}},
            {"ports.extra", New String() {"PUERTOS ADICIONALES", "ADDITIONAL PORTS", "PORTS ADDICIONALS", "PORTS SUPPLÉMENTAIRES", "ZUSÄTZLICHE PORTS", "PORTE AGGIUNTIVE", "PORTAS ADICIONAIS"}},
            {"ports.example", New String() {"Ejemplo: 81, 10000-10010", "Example: 81, 10000-10010", "Exemple: 81, 10000-10010", "Exemple : 81, 10000-10010", "Beispiel: 81, 10000-10010", "Esempio: 81, 10000-10010", "Exemplo: 81, 10000-10010"}},
            {"ports.identify", New String() {" Opciones de identificación ", " Identification options ", " Opcions d’identificació ", " Options d’identification ", " Identifikationsoptionen ", " Opzioni di identificazione ", " Opções de identificação "}},
            {"ports.resolveDns", New String() {"Resolver nombre DNS", "Resolve DNS name", "Resol nom DNS", "Résoudre le nom DNS", "DNS-Namen auflösen", "Risolvi nome DNS", "Resolver nome DNS"}},
            {"ports.resolveMac", New String() {"Obtener MAC y fabricante (red local)", "Get MAC and vendor (LAN)", "Obtén MAC i fabricant (xarxa local)", "Lire MAC et fabricant (LAN)", "MAC und Hersteller ermitteln (LAN)", "Ottieni MAC e produttore (LAN)", "Obter MAC e fabricante (LAN)"}},
            {"ports.timeoutPort", New String() {"Puerto (ms)", "Port (ms)", "Port (ms)", "Port (ms)", "Port (ms)", "Porta (ms)", "Porta (ms)"}},
            {"ports.threads", New String() {"Hilos", "Threads", "Fils", "Threads", "Threads", "Thread", "Threads"}},
            {"ports.hint", New String() {"Más puertos y timeouts altos aumentan la precisión, pero alargan el escaneo.", "More ports and higher timeouts improve coverage but increase scan time.", "Més ports i temps d’espera alts allarguen l’exploració.", "Plus de ports et des délais élevés prolongent l’analyse.", "Mehr Ports und höhere Zeitlimits verlängern den Scan.", "Più porte e timeout elevati prolungano la scansione.", "Mais portas e limites altos prolongam a análise."}},
            {"action.ok", New String() {"Aceptar", "OK", "Accepta", "Valider", "OK", "Accetta", "Aceitar"}},
            {"action.cancel", New String() {"Cancelar", "Cancel", "Cancel·la", "Annuler", "Abbrechen", "Annulla", "Cancelar"}},
            {"action.close", New String() {"Cerrar", "Close", "Tanca", "Fermer", "Schließen", "Chiudi", "Fechar"}},
            {"action.copy", New String() {"Copiar", "Copy", "Copia", "Copier", "Kopieren", "Copia", "Copiar"}},
            {"action.refresh", New String() {"Actualizar", "Refresh", "Actualitza", "Actualiser", "Aktualisieren", "Aggiorna", "Atualizar"}},
            {"ports.max1024", New String() {"Se permiten como máximo 1.024 puertos distintos por barrido.", "At most 1,024 distinct ports are allowed per scan.", "Es permeten com a màxim 1.024 ports diferents per exploració.", "Maximum de 1 024 ports différents par analyse.", "Maximal 1.024 verschiedene Ports je Scan zulässig.", "Sono consentite al massimo 1.024 porte per scansione.", "Máximo de 1.024 portas diferentes por análise."}},
            {"ports.warnIntensive", New String() {"Has seleccionado {0} puertos por cada dirección IP." & Environment.NewLine & "" & Environment.NewLine & "Este perfil puede ser identificado como un escaneo intensivo por herramientas de seguridad." & Environment.NewLine & "¿Deseas utilizarlo durante esta sesión?", "You selected {0} ports per IP address." & Environment.NewLine & "" & Environment.NewLine & "Security tools may flag this as an intensive scan." & Environment.NewLine & "Use it for this session?", "Has triat {0} ports per adreça IP." & Environment.NewLine & "" & Environment.NewLine & "Les eines de seguretat ho poden detectar com a exploració intensiva." & Environment.NewLine & "Vols utilitzar-ho durant aquesta sessió?", "Vous avez sélectionné {0} ports par adresse IP." & Environment.NewLine & "" & Environment.NewLine & "Des outils de sécurité peuvent signaler ce scan intensif." & Environment.NewLine & "L’utiliser pendant cette session ?", "Sie haben {0} Ports je IP-Adresse ausgewählt." & Environment.NewLine & "" & Environment.NewLine & "Sicherheitssoftware kann dies als intensiven Scan melden." & Environment.NewLine & "In dieser Sitzung verwenden?", "Hai selezionato {0} porte per indirizzo IP." & Environment.NewLine & "" & Environment.NewLine & "Gli strumenti di sicurezza possono rilevare una scansione intensiva." & Environment.NewLine & "Usarle in questa sessione?", "Selecionou {0} portas por endereço IP." & Environment.NewLine & "" & Environment.NewLine & "As ferramentas de segurança podem sinalizar uma análise intensiva." & Environment.NewLine & "Utilizar nesta sessão?"}},
            {"ports.noports", New String() {"No se comprobará ningún puerto. Sólo se descubrirán equipos que respondan a ping." & Environment.NewLine & "¿Deseas continuar?", "No ports will be checked. Only devices replying to ping will be found." & Environment.NewLine & "Continue?", "No es comprovarà cap port. Només es detectaran equips que responguin a ping." & Environment.NewLine & "Vols continuar?", "Aucun port ne sera testé. Seuls les appareils répondant au ping seront détectés." & Environment.NewLine & "Continuer ?", "Es werden keine Ports geprüft. Nur Geräte mit Ping-Antwort werden gefunden." & Environment.NewLine & "Fortfahren?", "Nessuna porta verrà controllata. Saranno trovati solo i dispositivi che rispondono al ping." & Environment.NewLine & "Continuare?", "Nenhuma porta será verificada. Só dispositivos que respondam ao ping serão encontrados." & Environment.NewLine & "Continuar?"}},
            {"ports.noportsTitle", New String() {"Sin puertos TCP", "No TCP ports", "Sense ports TCP", "Sans ports TCP", "Keine TCP-Ports", "Senza porte TCP", "Sem portas TCP"}},
            {"ports.badRange", New String() {"Rango de puertos no válido: {0}", "Invalid port range: {0}", "Rang de ports no vàlid: {0}", "Plage de ports invalide : {0}", "Ungültiger Portbereich: {0}", "Intervallo di porte non valido: {0}", "Intervalo de portas inválido: {0}"}},
            {"ports.badPort", New String() {"Puerto no válido: {0}", "Invalid port: {0}", "Port no vàlid: {0}", "Port invalide : {0}", "Ungültiger Port: {0}", "Porta non valida: {0}", "Porta inválida: {0}"}},
            {"ports.tooMany", New String() {"Se permiten como máximo {0} puertos por barrido.", "A maximum of {0} ports per scan is allowed.", "Es permeten com a màxim {0} ports per exploració.", "Maximum de {0} ports par analyse.", "Maximal {0} Ports je Scan zulässig.", "Massimo {0} porte per scansione.", "Máximo de {0} portas por análise."}},
            {"net.window", New String() {"Seleccionar red local", "Select local network", "Selecciona xarxa local", "Choisir un réseau local", "Lokales Netzwerk wählen", "Seleziona rete locale", "Selecionar rede local"}},
            {"net.title", New String() {"REDES IPv4 DETECTADAS", "DETECTED IPv4 NETWORKS", "XARXES IPv4 DETECTADES", "RÉSEAUX IPv4 DÉTECTÉS", "ERKANNTE IPv4-NETZE", "RETI IPv4 RILEVATE", "REDES IPv4 DETETADAS"}},
            {"net.subtitle", New String() {"Se muestran todas las IPv4 configuradas. Selecciona un único rango para explorar.", "All configured IPv4 addresses are shown. Select one range to scan.", "Es mostren totes les IPv4 configurades. Tria un rang per explorar.", "Toutes les IPv4 configurées sont affichées. Choisissez une plage.", "Alle konfigurierten IPv4-Adressen werden angezeigt. Einen Bereich wählen.", "Sono mostrati tutti gli IPv4 configurati. Scegli un intervallo.", "São mostrados todos os IPv4 configurados. Escolha um intervalo."}},
            {"net.adapter", New String() {"Adaptador", "Adapter", "Adaptador", "Adaptateur", "Adapter", "Scheda", "Adaptador"}},
            {"net.address", New String() {"Dirección IPv4", "IPv4 address", "Adreça IPv4", "Adresse IPv4", "IPv4-Adresse", "Indirizzo IPv4", "Endereço IPv4"}},
            {"net.mask", New String() {"Máscara", "Mask", "Màscara", "Masque", "Maske", "Maschera", "Máscara"}},
            {"net.gateway", New String() {"Puerta de enlace", "Gateway", "Porta d’enllaç", "Passerelle", "Gateway", "Gateway", "Gateway"}},
            {"net.suggest", New String() {"Rango propuesto", "Suggested range", "Rang proposat", "Plage proposée", "Vorgeschlagener Bereich", "Intervallo proposto", "Intervalo proposto"}},
            {"net.select", New String() {"Selecciona una dirección IPv4.", "Select an IPv4 address.", "Selecciona una adreça IPv4.", "Sélectionnez une adresse IPv4.", "Wählen Sie eine IPv4-Adresse.", "Seleziona un indirizzo IPv4.", "Selecione um endereço IPv4."}},
            {"net.use", New String() {"Usar este rango", "Use this range", "Utilitza aquest rang", "Utiliser cette plage", "Bereich verwenden", "Usa intervallo", "Usar este intervalo"}},
            {"net.details", New String() {"Tipo: {0} · Estado: {1} · Origen: {2} · Rango: {3}", "Type: {0} · Status: {1} · Source: {2} · Range: {3}", "Tipus: {0} · Estat: {1} · Origen: {2} · Rang: {3}", "Type : {0} · État : {1} · Source : {2} · Plage : {3}", "Typ: {0} · Status: {1} · Quelle: {2} · Bereich: {3}", "Tipo: {0} · Stato: {1} · Origine: {2} · Intervallo: {3}", "Tipo: {0} · Estado: {1} · Origem: {2} · Intervalo: {3}"}},
            {"net.source.interface", New String() {"Interfaz de red", "Network interface", "Interfície de xarxa", "Interface réseau", "Netzwerkschnittstelle", "Interfaccia di rete", "Interface de rede"}},
            {"net.source.windows", New String() {"Configuración IPv4 de Windows", "Windows IPv4 configuration", "Configuració IPv4 de Windows", "Configuration IPv4 Windows", "Windows-IPv4-Konfiguration", "Configurazione IPv4 Windows", "Configuração IPv4 do Windows"}},
            {"net.source.wmi", New String() {"Configuración de Windows (WMI)", "Windows configuration (WMI)", "Configuració de Windows (WMI)", "Configuration Windows (WMI)", "Windows-Konfiguration (WMI)", "Configurazione Windows (WMI)", "Configuração do Windows (WMI)"}},
            {"net.adapter.generic", New String() {"Adaptador de red", "Network adapter", "Adaptador de xarxa", "Adaptateur réseau", "Netzwerkadapter", "Scheda di rete", "Adaptador de rede"}},
            {"net.adapter.windows", New String() {"Adaptador Windows", "Windows adapter", "Adaptador Windows", "Adaptateur Windows", "Windows-Adapter", "Scheda Windows", "Adaptador Windows"}},
            {"net.unknown", New String() {"Desconocido", "Unknown", "Desconegut", "Inconnu", "Unbekannt", "Sconosciuto", "Desconhecido"}},
            {"public.window", New String() {"IP pública", "Public IP", "IP pública", "IP publique", "Öffentliche IP", "IP pubblico", "IP público"}},
            {"public.subtitle", New String() {"Consulta externa únicamente bajo demanda", "External lookup only on demand", "Consulta externa només a petició", "Consultation externe sur demande", "Externe Abfrage nur auf Anfrage", "Ricerca esterna solo su richiesta", "Consulta externa apenas a pedido"}},
            {"public.query", New String() {"Consultando la dirección pública...", "Looking up public address...", "Consultant l’adreça pública...", "Recherche de l’adresse publique...", "Öffentliche Adresse wird abgefragt...", "Ricerca indirizzo pubblico...", "A consultar endereço público..."}},
            {"public.pending", New String() {"Fuente: pendiente", "Source: pending", "Origen: pendent", "Source : en attente", "Quelle: ausstehend", "Fonte: in attesa", "Fonte: pendente"}},
            {"public.source", New String() {"Fuente: {0}", "Source: {0}", "Origen: {0}", "Source : {0}", "Quelle: {0}", "Fonte: {0}", "Fonte: {0}"}},
            {"public.privacy", New String() {"Al abrir o actualizar se contacta un servicio externo por HTTPS. No se envían datos del escaneo y la IP obtenida no se guarda.", "Opening or refreshing contacts an external HTTPS service. Scan data is never sent and the returned IP is not saved.", "En obrir o actualitzar es contacta un servei HTTPS extern. No s’envien dades d’exploració ni es desa la IP.", "Ouvrir ou actualiser contacte un service HTTPS externe. Aucune donnée de scan n’est envoyée et l’IP n’est pas conservée.", "Beim Öffnen oder Aktualisieren wird ein externer HTTPS-Dienst kontaktiert. Scan-Daten und IP werden nicht gespeichert.", "All’apertura o aggiornamento si contatta un servizio HTTPS esterno. Dati scansione e IP non vengono salvati.", "Ao abrir ou atualizar, é contactado um serviço HTTPS externo. Dados da análise e IP não são guardados."}},
            {"public.detected", New String() {"Dirección pública detectada", "Public address detected", "Adreça pública detectada", "Adresse publique détectée", "Öffentliche Adresse erkannt", "Indirizzo pubblico rilevato", "Endereço público detetado"}},
            {"public.unavailable", New String() {"No disponible", "Unavailable", "No disponible", "Indisponible", "Nicht verfügbar", "Non disponibile", "Indisponível"}},
            {"public.noresponse", New String() {"Fuente: sin respuesta", "Source: no response", "Origen: sense resposta", "Source : sans réponse", "Quelle: keine Antwort", "Fonte: nessuna risposta", "Fonte: sem resposta"}},
            {"public.failed", New String() {"No se pudo obtener la IP. Comprueba Internet, proxy o firewall.", "Unable to obtain IP. Check Internet, proxy or firewall.", "No s’ha pogut obtenir la IP. Comprova Internet, proxy o tallafoc.", "Impossible d’obtenir l’IP. Vérifiez Internet, proxy ou pare-feu.", "IP nicht verfügbar. Internet, Proxy oder Firewall prüfen.", "Impossibile ottenere l’IP. Controlla rete, proxy o firewall.", "Não foi possível obter o IP. Verifique a Internet, proxy ou firewall."}},
            {"public.waiting", New String() {"Consultando...", "Querying...", "Consultant...", "Recherche...", "Abfrage läuft...", "Ricerca...", "A consultar..."}},
            {"public.copied", New String() {"Dirección copiada al portapapeles", "Address copied to clipboard", "Adreça copiada al porta-retalls", "Adresse copiée dans le presse-papiers", "Adresse in Zwischenablage kopiert", "Indirizzo copiato negli appunti", "Endereço copiado para a área de transferência"}},
            {"public.clipError", New String() {"Windows no permitió acceder al portapapeles.", "Windows denied access to the clipboard.", "Windows no ha permès accedir al porta-retalls.", "Windows a refusé l’accès au presse-papiers.", "Windows verweigerte den Zugriff auf die Zwischenablage.", "Windows ha negato l’accesso agli appunti.", "O Windows não permitiu aceder à área de transferência."}},
            {"about.window", New String() {"Acerca de RedScope", "About RedScope", "Quant a RedScope", "À propos de RedScope", "Über RedScope", "Informazioni su RedScope", "Sobre o RedScope"}},
            {"about.version", New String() {"Versión {0} · .NET Framework 4.8", "Version {0} · .NET Framework 4.8", "Versió {0} · .NET Framework 4.8", "Version {0} · .NET Framework 4.8", "Version {0} · .NET Framework 4.8", "Versione {0} · .NET Framework 4.8", "Versão {0} · .NET Framework 4.8"}},
            {"about.description", New String() {"Escáner IPv4 compacto para inventario y diagnóstico." & Environment.NewLine & "" & Environment.NewLine & "• Descubrimiento ICMP/TCP incluso si el ping está filtrado." & Environment.NewLine & "• DNS, MAC y fabricante desde una tabla local." & Environment.NewLine & "• Perfiles de puertos, pausa, búsqueda y CSV." & Environment.NewLine & "• Rastros ARP temporales identificados en gris." & Environment.NewLine & "• Portable: no guarda configuración ni historial." & Environment.NewLine & "• IP pública opcional, sólo bajo demanda." & Environment.NewLine & "• Sin telemetría de escaneos.", "Compact IPv4 scanner for inventory and diagnostics." & Environment.NewLine & "" & Environment.NewLine & "• ICMP/TCP discovery even if ping is filtered." & Environment.NewLine & "• DNS, MAC and manufacturer from a local table." & Environment.NewLine & "• Port profiles, pause, search and CSV." & Environment.NewLine & "• Temporary ARP traces marked in gray." & Environment.NewLine & "• Portable: no settings or history saved." & Environment.NewLine & "• Optional on-demand public IP lookup." & Environment.NewLine & "• No scan telemetry.", "Escàner IPv4 per a inventari i diagnòstic." & Environment.NewLine & "" & Environment.NewLine & "• Descobriment ICMP/TCP encara que es filtri el ping." & Environment.NewLine & "• DNS, MAC i fabricant amb una taula local." & Environment.NewLine & "• Perfils de ports, pausa, cerca i CSV." & Environment.NewLine & "• Rastres ARP temporals en gris." & Environment.NewLine & "• Portable: no desa configuració ni historial." & Environment.NewLine & "• IP pública opcional, sota demanda." & Environment.NewLine & "• Sense telemetria.", "Scanner IPv4 pour inventaire et diagnostic." & Environment.NewLine & "" & Environment.NewLine & "• Détection ICMP/TCP malgré le filtrage du ping." & Environment.NewLine & "• DNS, MAC et fabricant via une table locale." & Environment.NewLine & "• Profils de ports, pause, recherche et CSV." & Environment.NewLine & "• Traces ARP temporaires en gris." & Environment.NewLine & "• Portable : aucun réglage ni historique stocké." & Environment.NewLine & "• IP publique sur demande uniquement." & Environment.NewLine & "• Sans télémétrie.", "Kompakter IPv4-Scanner zur Inventarisierung." & Environment.NewLine & "" & Environment.NewLine & "• ICMP/TCP-Erkennung auch bei Ping-Sperre." & Environment.NewLine & "• DNS, MAC und Hersteller aus lokaler Tabelle." & Environment.NewLine & "• Portprofile, Pause, Suche und CSV." & Environment.NewLine & "• Temporäre ARP-Spuren grau markiert." & Environment.NewLine & "• Portabel: keine Konfiguration gespeichert." & Environment.NewLine & "• Öffentliche IP nur auf Anfrage." & Environment.NewLine & "• Keine Scan-Telemetrie.", "Scanner IPv4 per inventario e diagnostica." & Environment.NewLine & "" & Environment.NewLine & "• Ricerca ICMP/TCP anche se il ping è bloccato." & Environment.NewLine & "• DNS, MAC e produttore da tabella locale." & Environment.NewLine & "• Profili porte, pausa, ricerca e CSV." & Environment.NewLine & "• Tracce ARP temporanee in grigio." & Environment.NewLine & "• Portatile: nessun dato salvato." & Environment.NewLine & "• IP pubblico solo su richiesta." & Environment.NewLine & "• Nessuna telemetria.", "Scanner IPv4 para inventário e diagnóstico." & Environment.NewLine & "" & Environment.NewLine & "• Deteção ICMP/TCP mesmo com ping filtrado." & Environment.NewLine & "• DNS, MAC e fabricante numa tabela local." & Environment.NewLine & "• Perfis de portas, pausa, pesquisa e CSV." & Environment.NewLine & "• Rastos ARP temporários a cinzento." & Environment.NewLine & "• Portátil: não guarda definições nem histórico." & Environment.NewLine & "• IP público opcional, a pedido." & Environment.NewLine & "• Sem telemetria."}},
            {"about.owner", New String() {"Creador, diseñador y propietario: DavidYork · GitHub: @DavidYork-es", "Creator, designer and owner: DavidYork · GitHub: @DavidYork-es", "Creador, dissenyador i propietari: DavidYork · GitHub: @DavidYork-es", "Créateur, concepteur et propriétaire : DavidYork · GitHub : @DavidYork-es", "Ersteller, Designer und Inhaber: DavidYork · GitHub: @DavidYork-es", "Creatore, progettista e proprietario: DavidYork · GitHub: @DavidYork-es", "Criador, designer e proprietário: DavidYork · GitHub: @DavidYork-es"}},
            {"about.warning", New String() {"Uso responsable: explora únicamente redes propias o autorizadas.", "Responsible use: scan only networks you own or are authorized to test.", "Ús responsable: explora només xarxes pròpies o autoritzades.", "Usage responsable : n’analysez que des réseaux autorisés.", "Verantwortungsvoll handeln: nur eigene oder erlaubte Netze prüfen.", "Uso responsabile: scansiona solo reti proprie o autorizzate.", "Uso responsável: analise apenas redes próprias ou autorizadas."}},
            {"ip.empty", New String() {"Introduce una IP, un rango o una red CIDR.", "Enter an IP, range or CIDR network.", "Introdueix una IP, un rang o una xarxa CIDR.", "Saisissez une IP, une plage ou un réseau CIDR.", "IP, Bereich oder CIDR-Netz eingeben.", "Inserisci un IP, intervallo o rete CIDR.", "Introduza IP, intervalo ou rede CIDR."}},
            {"ip.limit", New String() {"El barrido está limitado a {0} direcciones por seguridad. Divide la red en varios rangos.", "Scans are limited to {0} addresses for safety. Split the network into ranges.", "L’exploració es limita a {0} adreces per seguretat. Divideix la xarxa.", "Analyse limitée à {0} adresses par sécurité. Divisez le réseau.", "Scan aus Sicherheitsgründen auf {0} Adressen begrenzt. Bereich aufteilen.", "Scansione limitata a {0} indirizzi per sicurezza. Dividi la rete.", "Análise limitada a {0} endereços por segurança. Divida a rede."}},
            {"ip.noUsable", New String() {"El rango no contiene ninguna dirección utilizable.", "Range contains no usable address.", "El rang no conté cap adreça utilitzable.", "La plage ne contient aucune adresse utilisable.", "Bereich enthält keine nutzbare Adresse.", "L’intervallo non contiene indirizzi utilizzabili.", "O intervalo não contém endereços utilizáveis."}},
            {"ip.invalid", New String() {"Dirección IPv4 no válida: {0}", "Invalid IPv4 address: {0}", "Adreça IPv4 no vàlida: {0}", "Adresse IPv4 invalide : {0}", "Ungültige IPv4-Adresse: {0}", "Indirizzo IPv4 non valido: {0}", "Endereço IPv4 inválido: {0}"}},
            {"ip.badStart", New String() {"Inicio de rango no válido: {0}", "Invalid range start: {0}", "Inici de rang no vàlid: {0}", "Début de plage invalide : {0}", "Ungültiger Bereichsanfang: {0}", "Inizio intervallo non valido: {0}", "Início do intervalo inválido: {0}"}},
            {"ip.badEnd", New String() {"Final de rango no válido: {0}", "Invalid range end: {0}", "Final de rang no vàlid: {0}", "Fin de plage invalide : {0}", "Ungültiges Bereichsende: {0}", "Fine intervallo non valida: {0}", "Fim do intervalo inválido: {0}"}},
            {"ip.badOrder", New String() {"El final del rango es anterior al inicio: {0}", "Range end precedes its start: {0}", "El final del rang és anterior a l’inici: {0}", "La fin de plage précède le début : {0}", "Bereichsende liegt vor dem Anfang: {0}", "Fine intervallo prima dell’inizio: {0}", "Fim do intervalo anterior ao início: {0}"}},
            {"ip.badCidr", New String() {"Red CIDR no válida: {0}", "Invalid CIDR network: {0}", "Xarxa CIDR no vàlida: {0}", "Réseau CIDR invalide : {0}", "Ungültiges CIDR-Netz: {0}", "Rete CIDR non valida: {0}", "Rede CIDR inválida: {0}"}},
            {"svc.20", New String() {"FTP datos", "FTP data", "FTP dades", "FTP données", "FTP-Daten", "FTP dati", "FTP dados"}},
            {"svc.515", New String() {"Impresión LPD", "LPD printing", "Impressió LPD", "Impression LPD", "LPD-Druck", "Stampa LPD", "Impressão LPD"}},
            {"svc.631", New String() {"IPP", "IPP", "IPP", "IPP", "IPP", "IPP", "IPP"}},
            {"svc.2001", New String() {"Terminal / serie", "Terminal / serial", "Terminal / sèrie", "Terminal / série", "Terminal / seriell", "Terminale / seriale", "Terminal / série"}},
            {"svc.5000", New String() {"Servicio TCP", "TCP service", "Servei TCP", "Service TCP", "TCP-Dienst", "Servizio TCP", "Serviço TCP"}},
            {"svc.7000", New String() {"Servicio TCP", "TCP service", "Servei TCP", "Service TCP", "TCP-Dienst", "Servizio TCP", "Serviço TCP"}},
            {"svc.8000", New String() {"HTTP alternativo", "Alternative HTTP", "HTTP alternatiu", "HTTP alternatif", "Alternatives HTTP", "HTTP alternativo", "HTTP alternativo"}},
            {"svc.8080", New String() {"HTTP proxy", "HTTP proxy", "Proxy HTTP", "Proxy HTTP", "HTTP-Proxy", "Proxy HTTP", "Proxy HTTP"}},
            {"svc.8443", New String() {"HTTPS alternativo", "Alternative HTTPS", "HTTPS alternatiu", "HTTPS alternatif", "Alternatives HTTPS", "HTTPS alternativo", "HTTPS alternativo"}},
            {"svc.9100", New String() {"Impresión RAW", "RAW printing", "Impressió RAW", "Impression RAW", "RAW-Druck", "Stampa RAW", "Impressão RAW"}},
            {"svc.10001", New String() {"Industrial / servidor serie", "Industrial / serial server", "Industrial / servidor sèrie", "Industriel / serveur série", "Industrie / serieller Server", "Industriale / server seriale", "Industrial / servidor série"}},
            {"svc.20000", New String() {"DNP3 / servicio", "DNP3 / service", "DNP3 / servei", "DNP3 / service", "DNP3 / Dienst", "DNP3 / servizio", "DNP3 / serviço"}},
            {"net.configured", New String() {"Configurada", "Configured", "Configurada", "Configurée", "Konfiguriert", "Configurata", "Configurada"}}
        }

        ' El idioma se determina una sola vez al iniciarse la aplicación.
        ' La selección manual permanece sólo durante esta ejecución.
        Private Shared _current As String = InitialLanguage()

        Private Sub New()
            ' Clase estática: impide instancias y estado persistente.
        End Sub

        ''' <summary>
        ''' Detecta la lengua de interfaz de Windows sin modificar la cultura
        ''' regional utilizada en números, fechas, direcciones IP o la red.
        ''' </summary>
        Private Shared Function InitialLanguage() As String
            Dim systemLanguage As String = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant()
            For Each code As String In Codes
                If String.Equals(code, systemLanguage, StringComparison.Ordinal) Then Return code
            Next
            Return "en"
        End Function

        ''' <summary>
        ''' Código del idioma activo; no se almacena en disco ni en el Registro.
        ''' </summary>
        Public Shared ReadOnly Property CurrentCode As String
            Get
                Return _current
            End Get
        End Property

        ''' <summary>
        ''' Cambia el idioma de esta sesión si pertenece al catálogo.
        ''' La actualización de controles vivos la ejecuta el formulario principal.
        ''' </summary>
        Public Shared Function SelectLanguage(code As String) As Boolean
            If String.IsNullOrEmpty(code) Then Return False
            For Each item As String In Codes
                If String.Equals(item, code, StringComparison.OrdinalIgnoreCase) Then
                    _current = item
                    Return True
                End If
            Next
            Return False
        End Function

        ''' <summary>
        ''' Busca un texto por código y sustituye sus parámetros según el orden
        ''' definido en el catálogo. Los textos no se usan como claves funcionales.
        ''' </summary>
        Public Shared Function T(key As String, ParamArray arguments As Object()) As String
            Dim rows As String() = Nothing
            If Not Catalog.TryGetValue(key, rows) Then Return "[" & key & "]"
            Dim index As Integer = Array.IndexOf(Codes, _current)
            If index < 0 OrElse index >= rows.Length Then index = 1
            Dim pattern As String = rows(index)
            If String.IsNullOrEmpty(pattern) Then pattern = rows(1)
            If arguments Is Nothing OrElse arguments.Length = 0 Then Return pattern
            Return String.Format(CultureInfo.CurrentCulture, pattern, arguments)
        End Function

        ''' <summary>
        ''' Traduce un servicio sólo si existe una descripción propia;
        ''' nombres técnicos de protocolos permanecen originales.
        ''' </summary>
        Public Shared Function ServiceLabel(port As Integer, originalName As String) As String
            Dim key As String = "svc." & port.ToString(CultureInfo.InvariantCulture)
            If Catalog.ContainsKey(key) Then Return T(key)
            Return originalName
        End Function

        ''' <summary>
        ''' Asocia un texto fijo a un control. Tag es exclusivamente una clave visual:
        ''' no se usa en controles que guardan objetos de resultados o perfiles.
        ''' </summary>
        Public Shared Sub Bind(control As Control, key As String)
            control.Tag = "L:" & key
            control.Text = T(key)
        End Sub

        ''' <summary>
        ''' Refresca textos fijos sin reconstruir el formulario ni su rejilla.
        ''' No toca datos, comentarios, filas, temporizadores, sockets ni selección.
        ''' </summary>
        Public Shared Sub RefreshControls(root As Control)
            For Each child As Control In root.Controls
                Dim code As String = TryCast(child.Tag, String)
                If code IsNot Nothing AndAlso code.StartsWith("L:", StringComparison.Ordinal) Then
                    child.Text = T(code.Substring(2))
                End If
                If child.HasChildren Then RefreshControls(child)
            Next
        End Sub

        ''' <summary>
        ''' Comprueba integridad del catálogo en tests sin efectos externos.
        ''' </summary>
        Public Shared Function MissingTranslations() As List(Of String)
            Dim missing As New List(Of String)()
            For Each entry As KeyValuePair(Of String, String()) In Catalog
                If entry.Value Is Nothing OrElse entry.Value.Length <> Codes.Length Then
                    missing.Add(entry.Key)
                Else
                    For index As Integer = 0 To Codes.Length - 1
                        If String.IsNullOrWhiteSpace(entry.Value(index)) Then
                            missing.Add(entry.Key & ":" & Codes(index))
                        End If
                    Next
                End If
            Next
            Return missing
        End Function
    End Class
End Namespace
