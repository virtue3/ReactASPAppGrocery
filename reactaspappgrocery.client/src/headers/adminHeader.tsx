import Container from 'react-bootstrap/Container';
import Nav from 'react-bootstrap/Nav';
import Navbar from 'react-bootstrap/Navbar';


export default function AdminHeader() {
    return (
        <Navbar bg="light">
            <Container fluid>
                <Navbar.Brand href="#">MegaMart Admin</Navbar.Brand>
                    <Nav className="me-auto">
                        <Nav.Link href="/Home">Consumer Site</Nav.Link>
                    </Nav>
            </Container>
        </Navbar>
    );
}
