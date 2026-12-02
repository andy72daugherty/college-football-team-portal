import requests
from bs4 import BeautifulSoup
from sqlalchemy import create_engine, MetaData
from sqlalchemy.orm import sessionmaker

# Step 1: Connect to SQL Server
engine = create_engine(
    'mssql+pyodbc://localhost\\SQLEXPRESS/FCFootball?driver=ODBC+Driver+17+for+SQL+Server'
)

metadata = MetaData()
metadata.reflect(bind=engine)
players_table = metadata.tables['Player']

# Step 2: State Abbreviation Fix
STATE_FIXES = {
    "Ala.": "AL", "Ark.": "AR", "Ariz.": "AZ", "Calif.": "CA", "Colo.": "CO", "Conn.": "CT",
    "Del.": "DE", "Fla.": "FL", "Ga.": "GA", "Ill.": "IL", "Ind.": "IN", "Iowa": "IA",
    "Kan.": "KS", "Ky.": "KY", "La.": "LA", "Md.": "MD", "Mass.": "MA", "Mich.": "MI",
    "Minn.": "MN", "Miss.": "MS", "Mo.": "MO", "Mont.": "MT", "Neb.": "NE", "Nev.": "NV",
    "N.H.": "NH", "N.J.": "NJ", "N.M.": "NM", "N.Y.": "NY", "N.C.": "NC", "N.D.": "ND",
    "Ohio": "OH", "Okla.": "OK", "Ore.": "OR", "Pa.": "PA", "R.I.": "RI", "S.C.": "SC",
    "S.D.": "SD", "Tenn.": "TN", "Texas": "TX", "Utah": "UT", "Vt.": "VT", "Va.": "VA",
    "Wash.": "WA", "W.Va.": "WV", "Wis.": "WI", "Wyo.": "WY", "D.C.": "DC"
}

# Step 3: Scrape Roster
url = "https://franklingrizzlies.com/sports/football/roster/2024"
res = requests.get(url)
soup = BeautifulSoup(res.text, "html.parser")

roster = []
players = soup.select("li.sidearm-roster-player")

for p in players:
    try:
        name = p.select_one("h3 a").get_text(strip=True)
        number = p.select_one(".sidearm-roster-player-jersey-number").get_text(strip=True)

        # Get only position abbreviation
        position_tag = p.select("div.sidearm-roster-player-position span.text-bold")
        position = position_tag[-1].get_text(strip=True) if position_tag else ""

        height = p.select_one(".sidearm-roster-player-height").get_text(strip=True)
        weight_raw = p.select_one(".sidearm-roster-player-weight").get_text(strip=True)
        academic_year = p.select_one(".sidearm-roster-player-academic-year").get_text(strip=True)
        hometown = p.select_one(".sidearm-roster-player-hometown").get_text(strip=True)
        high_school = p.select_one(".sidearm-roster-player-highschool").get_text(strip=True)

        # Clean weight
        try:
            weight = int(weight_raw.replace("lbs", "").strip())
        except ValueError:
            weight = None

        # Name
        name_parts = name.split(maxsplit=1)
        first_name = name_parts[0]
        last_name = name_parts[1] if len(name_parts) > 1 else ""

        # Hometown
        hometown_parts = hometown.split(",", maxsplit=1)
        city = hometown_parts[0].strip()
        raw_state = hometown_parts[1].strip() if len(hometown_parts) > 1 else ""
        state = STATE_FIXES.get(raw_state, raw_state[:2].upper())

        roster.append({
            "FirstName": first_name,
            "LastName": last_name,
            "Number": number,
            "Position": position,
            "Height": height,
            "Weight": weight,
            "AcademicYear": academic_year,
            "City": city,
            "State": state,
            "HighSchool": high_school
        })

    except Exception as e:
        print(f"Skipped during scraping: {e}")

print(f"Scraped {len(roster)} players. Beginning database insert...")

# Step 4: Insert
skipped = []

with engine.begin() as conn:
    for player in roster:
        try:
            conn.execute(players_table.insert().values(
                FirstName=player["FirstName"],
                LastName=player["LastName"],
                Number=player["Number"],
                Position=player["Position"],
                Height=player["Height"],
                Weight=player["Weight"],
                AcademicYear=player["AcademicYear"],
                City=player["City"],
                State=player["State"],
                HighSchool=player["HighSchool"],
                RosterYear=2024,
                Image=None,
                Bio=None
            ))
        except Exception as e:
            print(f"Skipped {player['FirstName']} {player['LastName']} -> {e}")
            skipped.append(player["FirstName"] + " " + player["LastName"])

# Final report
print("Finished inserting all valid players.")
if skipped:
    print(f"Skipped {len(skipped)} player(s):")
    for name in skipped:
        print(" -", name)
