import { NavLink } from "react-router-dom";
import "../styles/navbar.css";

const Navbar = () => {
  return (
    <nav className="navbar">
      <div className="navbar-title">
        Decision Support System
      </div>

      <div className="navbar-links">
        <NavLink
          to="/management"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          Management
        </NavLink>

        <NavLink
          to="/lpr-registration"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          LPR Registration
        </NavLink>

        <NavLink
          to="/evaluation"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          Evaluation
        </NavLink>

        <NavLink
          to="/results"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          Results
        </NavLink>

        <NavLink
          to="/pairwise-decision"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          Pairwise Decision
        </NavLink>

        <NavLink
          to="/collective-decision"
          className={({ isActive }) =>
            isActive ? "nav-link active" : "nav-link"
          }
        >
          Collective Decision
        </NavLink>
      </div>
    </nav>
  );
};

export default Navbar;