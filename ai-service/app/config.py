from dataclasses import dataclass
from os import getenv
from pathlib import Path
from zoneinfo import ZoneInfo

from dotenv import load_dotenv


load_dotenv(Path(__file__).resolve().parents[1] / ".env", override=False)
ISTANBUL = ZoneInfo("Europe/Istanbul")
LOCAL_SQL_SERVER = r"(local)\SQLEXPRESS"


def env_flag(name: str, default: str) -> bool:
    return getenv(name, default).strip().lower() in {"1", "true", "yes", "on"}


@dataclass(frozen=True)
class Settings:
    use_mock_data: bool
    sql_driver: str
    sql_server: str
    sql_database: str
    sql_username: str
    sql_password: str
    sql_trusted_connection: bool
    sql_encrypt: bool
    sql_trust_server_certificate: bool

    @classmethod
    def from_environment(cls) -> "Settings":
        sql_server = getenv("SQL_SERVER", LOCAL_SQL_SERVER)
        return cls(
            use_mock_data=env_flag("USE_MOCK_DATA", "false"),
            sql_driver=getenv("SQL_DRIVER", "ODBC Driver 18 for SQL Server"),
            sql_server=sql_server,
            sql_database=getenv("SQL_DATABASE", "StockPulseAI"),
            sql_username=getenv("SQL_USERNAME", ""),
            sql_password=getenv("SQL_PASSWORD", ""),
            sql_trusted_connection=env_flag("SQL_TRUSTED_CONNECTION", "true"),
            sql_encrypt=env_flag("SQL_ENCRYPT", "yes"),
            sql_trust_server_certificate=env_flag(
                "SQL_TRUST_SERVER_CERTIFICATE", "yes" if sql_server.casefold() == LOCAL_SQL_SERVER.casefold() else "no"
            ),
        )

    def connection_string(self) -> str:
        values = {
            "DRIVER": self.sql_driver,
            "SERVER": self.sql_server,
            "DATABASE": self.sql_database,
            "Encrypt": "yes" if self.sql_encrypt else "no",
            "TrustServerCertificate": "yes" if self.sql_trust_server_certificate else "no",
        }
        if self.sql_trusted_connection:
            values["Trusted_Connection"] = "yes"
        else:
            values.update(UID=self.sql_username, PWD=self.sql_password)
        return "".join(key + "={" + value.replace("}", "}}") + "};" for key, value in values.items())
